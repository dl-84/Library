# ContentDialog — Avalonia Inhaltsdialog

Modaler Dialog mit konfigurierbarem Header, beliebigem Inhalt-Control und Schließen-Button. Feste Größe (800 × 650), kein Rückgabewert.

Farben kommen automatisch aus dem Theme via `DynamicResource` — keine Brush-Properties nötig.

---

## Einbinden

### 1. Projektreferenz hinzufügen

```xml
<!-- YourApp.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Controls\ContentDialog\ContentDialog.csproj" />
</ItemGroup>
```

### 2. Namespace importieren

```csharp
using Controls.ContentDialog;
```

### 3. Dialog öffnen

```csharp
await new ContentDialog
{
    CloseText = "Schließen",
    DialogContent = myControl,   // beliebiges Avalonia-Control
    DialogTitle = "Einstellungen",
}.ShowDialog(window);
```

Breite überschreiben:

```csharp
new ContentDialog
{
    Width = 1000,
    ...
}
```

---

## Eigenschaften

| Property | Typ | Beschreibung |
|---|---|---|
| `CopyText` | `string?` | Text, den das Kopieren-Icon im Header in die Zwischenablage legt |
| `DialogContent` | `object?` | Control das im Inhaltsbereich angezeigt wird |
| `DialogTitle` | `string?` | Titeltext im Header |
| `IsDanger` | `bool` | Submit-Button als gefüllte `danger`-Variante (rot) |
| `IsSecondaryEnabled` | `bool` | Secondary-Button aktiv/inaktiv (Standard `true`) |
| `IsSubmitEnabled` | `bool` | Submit-Button aktiv/inaktiv (Standard `true`), z.B. an eine Pflichtfeld-Prüfung binden |
| `SecondaryIcon` | `Geometry?` | Icon vor dem Text des Secondary-Buttons |
| `SecondaryRequested` | `event` | Klick auf den Secondary-Button, der Dialog bleibt offen bis zum `Close` |
| `SecondaryText` | `string?` | Beschriftung des Secondary-Buttons (`outline`, links vom Submit-Button), ohne Text ausgeblendet |
| `SubmitIcon` | `Geometry?` | Icon vor dem Text des Submit-Buttons, z.B. `TrashOutlineIcon` |
| `SubmitText` | `string?` | Beschriftung des Submit-Buttons, ohne Text ausgeblendet |
| `SubmitValidator` | `Func<bool>?` | Prüfung vor dem Schließen per Submit — `false` hält den Dialog offen |

Die Buttons sind `IconButtonControl` (Projekt `IconButton`). Icons kommen aus dem `Icons`-Projekt und werden im Code per Ressourcen-Schlüssel geholt:

```csharp
SubmitIcon = Application.Current?.FindResource("TrashOutlineIcon") as Geometry,
```

---

## Theme-Ressourcen

Das Control liest folgende Keys via `DynamicResource` aus dem Theme:

| Key | Verwendung |
|---|---|
| `SurfaceBrush` | Dialog-Hintergrund und Header-Hintergrund |
| `AccentGreenBrush` | Schließen-Button Hintergrund (via `green`-Klasse) |
| `BorderLightBrush` | Trennlinie zwischen Header und Inhalt |
| `PrimaryBrush` | Header-Titelfarbe |
