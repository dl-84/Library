# Viewer — Avalonia Dokument-Betrachter

Zeigt ein Dokument als Seitenbilder untereinander. Schmale Seitenleiste links, nur Icons mit Tooltip: Zoom ein, Zoom aus, Breite anpassen, Höhe anpassen, darunter nach einer Trennlinie Speichern unter und Drucken. Strg bzw. Cmd + Mausrad zoomt ebenfalls. Mit gedrückter linker Maustaste lassen sich die Seiten im Fenster verschieben. Speichern nutzt den Dateidialog von Avalonia, Drucken öffnet auf allen Systemen einen eigenen Druckdialog (`ViewerPrintDialog`). `Viewer` ist ein eigenes Fenster mit eigenem Rahmen mit runden Ecken. Es besteht aus `ViewerSidebar`, `ViewerTitleBar` und `ViewerContent`, die nur innerhalb der Library verwendet werden. Die Seitenleiste reicht bis ganz nach oben, rechts daneben liegt eine Titelleiste im Grau des Seitenbereichs ohne sichtbaren Titel, nur mit den Knöpfen Minimieren, Maximieren bzw. Wiederherstellen und Schließen. Es ist nicht modal und hat keinen Besitzer, damit es sich minimieren lässt und nicht über dem Hauptfenster bleibt; es ist in der Größe änderbar und mehrere Fenster gleichzeitig sind möglich. Es sieht auf macOS, Windows und Linux gleich aus, es nutzt keine Systemknöpfe.

Farben kommen automatisch aus dem Theme via `DynamicResource` — keine Brush-Properties nötig. Die Texte bringt die Library in `Resources/Lang` mit (Deutsch und Englisch), die App gibt nur die Sprache vor.

---

## Einbinden

### 1. Projektreferenz hinzufügen

```xml
<!-- YourApp.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Controls\Viewer\Viewer.csproj" />
</ItemGroup>
```

### 2. Namespace importieren

```csharp
using Controls.Viewer;
```

### 3. Fenster öffnen

```csharp
Viewer viewer = new() { Culture = new CultureInfo("de"), Subject = "Muster Erika" };
viewer.Document = pdfBytes;
viewer.Images = pagePngs;
viewer.OperationFailed += (_, exception) => ShowError(exception.Message);

viewer.ShowOnScreenOf(owner);
```

Die Seitenbilder werden als Bytes übergeben (z. B. PNG). Der Viewer wandelt sie um und gibt sie beim Schließen frei.

---

## Eigenschaften

| Property | Typ | Beschreibung |
|---|---|---|
| `Culture` | `CultureInfo?` | Sprache der Tooltips, ohne Wert gilt die Sprache des Systems. Die Sprache gilt für alle offenen Viewer gemeinsam. Die Texte liegen in `Resources/Lang` (Deutsch und Englisch, Englisch für alle anderen Sprachen) |
| `Document` | `byte[]?` | Bytes des Originaldokuments zum Speichern und Drucken. Ohne Wert sind beide Buttons ausgeblendet |
| `Images` | `IReadOnlyList<byte[]>?` | Seitenbilder (z. B. PNG) in Anzeigereihenfolge. Beim Öffnen passt sich der Zoom an die Höhe der ersten Seite an, bis zum ersten manuellen Zoom |
| `PrintImagesProvider` | `Func<Task<IReadOnlyList<byte[]>>>?` | Seitenbilder in Druckauflösung (empfohlen 300 dpi), wird erst beim Drucken aufgerufen und nur unter Windows gebraucht |
| `Subject` | `string?` | Wofür das Ergebnis ist, z. B. der Name. Daraus entstehen Fenstertitel und Dateiname beim Speichern: „Ergebnis Muster Erika“ bzw. „Ergebnis Muster Erika.pdf“ |

| Ereignis | Beschreibung |
|---|---|
| `OperationFailed` | Speichern oder Drucken ist fehlgeschlagen, liefert die `Exception` |

Der Titel erscheint in Taskleiste und Fensterliste, nicht im Fenster. `Document` wird als PDF gespeichert und gedruckt. Das Fenster wird mit `ShowOnScreenOf(TopLevel)` angezeigt: Es setzt die Höhe auf 90 % der Arbeitsfläche des Bildschirms von `TopLevel` (ohne Taskleiste, Dock und Menüleiste), höchstens 1080 px. Die Breite berechnet es aus der Höhe und dem Seitenverhältnis der ersten Seite, so dass die Seite links und rechts 24 px Abstand zum Rand hat. Gesetzt wird beides, bevor das Fenster erscheint, danach wird es auf dem Bildschirm zentriert. Ein gesetztes `Width` wird dabei überschrieben, wenn `Images` Seiten enthält. Diese Breite ist zugleich die Mindestbreite (`MinWidth`), das Fenster wird also nicht schmaler als die Seite beim Öffnen. Verschieben geht an der Titelleiste, ein Doppelklick darauf maximiert. Maximiert hat das Fenster keine runden Ecken. Die Größe lässt sich am Rand ändern (`WindowDecorations="BorderOnly"`).

---

## Drucken

Eigener Dialog auf allen Systemen: Drucker, Farbdruck, beidseitig (lange Kante), Seiten (alles oder Bereich), Kopien (immer sortiert). Kann ein Drucker etwas nicht, ist der Schalter gesperrt. Fehler und „kein Drucker“ kommen als `OperationFailed`.

| System | Wie |
|---|---|
| macOS, Linux | `PrinterServiceUnix`: Drucker und Fähigkeiten aus `lpstat` und `lpoptions`, `lp` druckt die PDF (Vektor). Erkannt werden nur die Optionen `ColorModel` und `Duplex`; Treiber mit eigenen Namen gelten als schwarzweiß bzw. einseitig. Die PDF liegt dafür kurz im Temp-Ordner (`Viewer_<GUID>`) |
| Windows | `PrinterServiceWindows`: `System.Drawing.Common`, gedruckt werden Seitenbilder (Raster), auf die Blattgröße skaliert. Die Bilder liefert `PrintImagesProvider`, ohne ihn gelten die Vorschaubilder aus `Images` |

---|---|
| macOS, Linux | Eigener Dialog: Drucker, Farbdruck, beidseitig (lange Kante), Seiten (alles oder Bereich), Kopien (immer sortiert). Drucker und Fähigkeiten kommen aus `lpstat` und `lpoptions`, gedruckt wird mit `lp`. Kann ein Drucker etwas nicht, ist der Schalter gesperrt. Erkannt werden nur die Optionen `ColorModel` und `Duplex`; Treiber mit eigenen Namen gelten als schwarzweiß bzw. einseitig. Fehler und „kein Drucker“ kommen als `OperationFailed` |
| Windows | Das Shell-Verb `print` des Standardprogramms. Kennt das Programm das Verb nicht, wird die Datei normal geöffnet und `OperationFailed` mit einem Hinweis ausgelöst |

Die Druckdatei liegt im Temp-Ordner (`Viewer_<GUID>`), bei macOS und Linux wird sie nach dem Druck gelöscht, unter Windows beim nächsten Druck.

---

## Theme-Abhängigkeiten

Der Viewer bringt kein eigenes Theme mit. Die App muss ein Theme einbinden, das diese Ressourcen liefert (Lagoon tut das). Fehlt etwas, erzeugt Avalonia keinen Fehler, die Fläche bleibt dann ohne Farbe.

| Ressource | Verwendung |
|---|---|
| `AppBackgroundAltBrush` | Hintergrund von Fenster, Titelleiste und hinter den Seiten, Hover der Fensterknöpfe |
| `BorderLightBrush` | Linie unter dem Titel des Druckdialogs |
| `CornerRadiusMedium` | Rundung von Fenster und Druckdialog |
| `InteractiveBrush` | Symbole der Titelleiste |
| `NavigationBackgroundBrush` | Hintergrund der Seitenleiste |
| `NavigationForegroundBrush` | Symbole und Fokusrahmen in der Seitenleiste |
| `NavigationHoverBrush` | Hover und Druck der Symbole in der Seitenleiste |
| `NavigationTextMutedBrush` | Trennlinie vor Speichern und Drucken |
| `OverlayBrush` | Abdunkeln des Viewers, solange der Druckdialog offen ist |
| `SpacingSmall` | Abstände in der Seitenleiste und im Druckdialog |
| `SpacingXSmall` | Abstand zum Hinweis im Druckdialog |
| `SurfaceBrush` | Hintergrund des Druckdialogs |

Der Druckdialog nutzt außerdem die Theme-Klassen `h4`, `icon-action`, `settings-row`, `settings-row-label`, `settings-row-description`, `settings-row-divider`, `button-content`, `button-icon` und den `NumericUpDown`-Stil von Lagoon.

Die Symbole der Seitenleiste (`sidebar-action`) und der Titelleiste (`window-action`) sind `Button` mit Klassen, die der Viewer selbst definiert. Sie sind per Tab erreichbar und haben einen sichtbaren Fokusrahmen. Ihr Name für Bildschirmleser ist derselbe Text wie der Tooltip.
