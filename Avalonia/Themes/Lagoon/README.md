# Lagoon — Avalonia UI Theme

Avalonia-Theme in Petrol und Grün. Enthält Farb-Tokens, Brush-Keys, Typografie und Control-Styles für alle Standard-Controls.

---

## Einbinden

### 1. Projektreferenz hinzufügen

```xml
<!-- YourApp.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Themes\Lagoon\Lagoon.csproj" />
</ItemGroup>
```

### 2. App.axaml anpassen

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:themes="using:Themes.Lagoon"
             x:Class="YourApp.App"
             RequestedThemeVariant="Light">

    <Application.Styles>
        <FluentTheme />
        <themes:Lagoon />
    </Application.Styles>

</Application>
```

---

## Farb-Tokens

Rohe `Color`-Werte aus `Colors.axaml`. Direkt verwendbar als `{DynamicResource …Color}`.

### Markenfarben

| Key | Hex | Bedeutung |
|---|---|---|
| `PrimaryDarkColor` | `#012a38` | Dunkelgrün-Blau (Primärfarbe) |
| `PrimaryDarkerColor` | `#102330` | Hover-Variante von Primary |
| `NearBlackColor` | `#161922` | Nahezu Schwarz (Überschriften) |
| `SecondaryColor` | `#8fbb32` | Grün (Sekundärfarbe) |
| `SecondaryDarkColor` | `#8bb820` | Hover-Variante von Secondary |
| `InteractiveColor` | `#1b4f5f` | Petrol — Buttons, Rahmen von Eingabefeldern, CheckBox/RadioButton |
| `InteractiveDarkColor` | `#143f4c` | Hover-Variante von Interactive |
| `NavigationActiveColor` | `#1a404c` | Hintergrund des aktiven Navigations-Eintrags |
| `NavigationDividerColor` | `#153b48` | Trennlinie in der Navigation |
| `NavigationStatusErrorColor` | `#e06666` | Fehler-Status auf dunkler Navigation (hellerer Rotton für Kontrast) |
| `NavigationTextMutedColor` | `#899ca2` | Abschnittsüberschriften und Status-Details in der Navigation |
| `NavigationTextSecondaryColor` | `#afbbbf` | Status-Bezeichnungen in der Navigation |
| `IconActionColor` | `#8db92e` | Icon-Button (Ruhezustand) |
| `IconActionHoverColor` | `#769c24` | Icon-Button (Hover) |

### Text

| Key | Hex | Bedeutung |
|---|---|---|
| `TextPrimaryColor` | `#333333` | Fließtext |
| `TextSecondaryColor` | `#626262` | Sekundärer Text |
| `TextMutedColor` | `#677880` | Gedämpfter Text, Captions, Beschreibungen (4,6:1 auf Weiß) |
| `TextDisabledColor` | `#7d8d93` | Deaktivierter Text, Icon und Button-Beschriftung |
| `TextOnDarkColor` | `#f9f9f9` | Text auf dunklem Hintergrund |
| `TextWhiteColor` | `#ffffff` | Reines Weiß |
| `TableHeaderTextColor` | `#5e6e78` | Tabellen-Spaltenheader-Text |

### Hintergründe

| Key | Hex | Bedeutung |
|---|---|---|
| `BackgroundWhiteColor` | `#ffffff` | Reiner weißer Hintergrund |
| `BackgroundLightColor` | `#eef1f2` | Heller App-Hintergrund |
| `BackgroundSubtleColor` | `#f6f8f9` | Sehr subtiler Hintergrund |
| `BackgroundMutedColor` | `#f0f4f5` | Gedämpfter Hintergrund, Hover von Listen/Tabellen |

### Semantisch

| Key | Hex | Bedeutung |
|---|---|---|
| `SuccessColor` | `#5f8020` | Erfolg auf hellem Grund (Text, Icons, Erfolgs-Card) |
| `WarningColor` | `#e5b80d` | Warnung |
| `ErrorColor` | `#962317` | Fehler |

### Rahmen

| Key | Hex | Bedeutung |
|---|---|---|
| `BorderLightColor` | `#e1e6e8` | Heller Rahmen |
| `BorderInputColor` | `#84979d` | Rahmen von Eingabefeldern im Ruhezustand (3:1 auf Weiß) |
| `BorderMediumColor` | `#cccccc` | Mittlerer Rahmen |
| `BorderDarkColor` | `#012a38` | Dunkler Rahmen (= Primary) |
| `BorderTableColor` | `#d7dee1` | Trennlinie unter Tabellen-Header |

### Sonstige

| Key | Hex | Bedeutung |
|---|---|---|
| `OverlayColor` | `#99000000` | Halbtransparentes Overlay |

---

## Brush-Keys

Fertige `SolidColorBrush`-Instanzen aus `Brushes.axaml`. Für `DynamicResource`-Bindungen in AXAML und `Application.Current.TryGetResource()` in C#.

### App-Hintergrund

| Key | Bedeutung |
|---|---|
| `AppBackgroundBrush` | Haupt-App-Hintergrund (weiß) |
| `AppBackgroundAltBrush` | Alternativer Hintergrund (hellgrau) |
| `AppBackgroundTintBrush` | Blau getönter Hintergrund (Hover, Tint) |

### Surface

| Key | Bedeutung |
|---|---|
| `SurfaceBrush` | Card- und Panel-Hintergrund (weiß) |
| `SurfaceSubtleBrush` | Subtiler Surface-Hintergrund |

### Primär

| Key | Bedeutung |
|---|---|
| `PrimaryBrush` | Dunkelgrün-Blau |
| `PrimaryForegroundBrush` | Text auf Primary (weiß) |
| `PrimaryHoverBrush` | Primary Hover-Zustand |

### Sekundär (Grün)

| Key | Bedeutung |
|---|---|
| `SecondaryBrush` | Grün |
| `SecondaryForegroundBrush` | Text auf Secondary (weiß) |
| `SecondaryHoverBrush` | Secondary Hover-Zustand |

### Text

| Key | Bedeutung |
|---|---|
| `TextPrimaryBrush` | Primärer Fließtext |
| `TextSecondaryBrush` | Sekundärer Text |
| `TextMutedBrush` | Dezenter Text, Captions |
| `TextDisabledBrush` | Deaktivierter Text |
| `TextOnDarkBrush` | Text auf dunklem Hintergrund |
| `TextWhiteBrush` | Reines Weiß |
| `TextNearBlackBrush` | Nahezu Schwarz |
| `TableHeaderTextBrush` | Tabellen-Spaltenheader-Text |

### Links

| Key | Bedeutung |
|---|---|
| `LinkBrush` | Link-Farbe (Secondary/Grün) |
| `LinkHoverBrush` | Link Hover-Farbe (Interactive) |

### Eingabefelder

| Key | Bedeutung |
|---|---|
| `InputBackgroundBrush` | Hintergrund von TextBox, ComboBox |
| `InputBorderBrush` | Rahmen im Ruhezustand (TextBox, ComboBox, NumericUpDown, CheckBox, RadioButton) |
| `InteractiveBrush` | Einheitliche Akzentfarbe: Buttons, Eingabefeld-Rahmen bei Hover/Fokus, CheckBox/RadioButton, Icon-Actions, Links, Auswahl, Fortschritt |
| `InteractiveHoverBrush` | Hover/Fokus-Zustand von `InteractiveBrush` |
| `InputForegroundBrush` | Text in Eingabefeldern |
| `InputPlaceholderBrush` | Platzhaltertext |

### Rahmen

| Key | Bedeutung |
|---|---|
| `BorderLightBrush` | Heller Trennrahmen |
| `BorderMediumBrush` | Mittlerer Rahmen |
| `BorderBrandBrush` | Marken-Rahmen (Primary) |
| `BorderTableBrush` | Trennlinie unter Tabellen-Header |

### Navigation

| Key | Bedeutung |
|---|---|
| `NavigationBackgroundBrush` | Navigations-Hintergrund |
| `NavigationForegroundBrush` | Navigations-Text |
| `NavigationActiveBrush` | Aktiver Navigations-Eintrag |
| `NavigationDividerBrush` | Trennlinie in der Navigation (`Border.navigation-divider`) |
| `NavigationStatusErrorBrush` | Ring des getrennten Status-Punkts (`Ellipse.navigation-status-dot.disconnected`) |
| `NavigationStatusSuccessBrush` | Gefüllter Status-Punkt (`Ellipse.navigation-status-dot`, Secondary) |
| `NavigationTextMutedBrush` | Abschnittsüberschriften und Status-Details |
| `NavigationTextSecondaryBrush` | Status-Bezeichnungen |
| `NavigationHoverBrush` | Hover-Zustand Navigation |
| `NavigationActiveTextBrush` | Text im aktiven Eintrag |

### Icons

| Key | Bedeutung |
|---|---|
| `IconActionBrush` | Icon-Button (Ruhezustand) |
| `IconActionHoverBrush` | Icon-Button (Hover) |

### Footer

| Key | Bedeutung |
|---|---|
| `FooterBackgroundBrush` | Footer-Hintergrund |
| `FooterForegroundBrush` | Footer-Text |
| `FooterLinkBrush` | Footer-Link |
| `FooterLinkHoverBrush` | Footer-Link Hover |

### Semantisch

| Key | Bedeutung |
|---|---|
| `SuccessBrush` | Erfolg |
| `WarningBrush` | Warnung |
| `ErrorBrush` | Fehler |

### Sonstige

| Key | Bedeutung |
|---|---|
| `OverlayBrush` | Halbtransparentes Dialog-Overlay |

---

## Style-Klassen

### TextBlock

| Klasse | Beschreibung |
|---|---|
| `h1` | Überschrift Ebene 1 (SemiBold, XLarge) |
| `h2` | Überschrift Ebene 2 (SemiBold, Large, Primary) |
| `h3` | Überschrift Ebene 3 (SemiBold, MediumLarge, Primary) |
| `h4` | Überschrift Ebene 4 (SemiBold, Medium, Primary) |
| `secondary` | Sekundärer Text (14 px) |
| `muted` | Dezenter Text (12 px) |
| `caption` | Caption (11 px) |
| `label` | Feldbeschriftung (FontSizeSmall, Medium, Primary) |
| `on-dark` | Text auf dunklem Hintergrund |
| `hint-error` | Fehlerhinweis (12 px, Error) |
| `hint-success` | Erfolgshinweis (12 px, Success) |
| `table-header` | Tabellen-Spaltenheader (FontSizeSmall, Medium, TableHeader-Foreground) |
| `table-link` | Klickbarer Link in Tabelle (Underline, Interactive) |

### Button

| Klasse | Beschreibung |
|---|---|
| *(keine)* | Standard-Button (Interactive/Petrol) |
| `green` | Sekundär/Grün-Button |
| `outline` | Umrandeter Button (Interactive/Petrol), Hover gefüllt |
| `ghost` | Transparenter Button mit Hover |
| `danger` | Roter Gefahren-Button |
| `small` | Schmalere Breite (120 px) |
| `large` | Breitere Breite (220 px) |

### Navigation-Status (`Styles/NavigationStatus.axaml`)

Statusblock unten in der Sidebar: Bezeichnung, Detailzeile und Status-Punkt. Gefüllter Punkt = verbunden, Ring = getrennt (Zustand über Form, nicht nur Farbe).

| Klasse | Beschreibung |
|---|---|
| `StackPanel.navigation-status-list` | Container, 16 px Abstand unten, 4 px zwischen Zeilen |
| `Border.navigation-divider` | Trennlinie über dem Statusblock |
| `Grid.navigation-status` | Statuszeile, 44 px hoch, Spalten `*,Auto` lokal setzen |
| `TextBlock.navigation-status-label` | Bezeichnung (FontSizeSmall) |
| `TextBlock.navigation-status-detail` | Detail (FontSizeCaption, tabellarische Ziffern, abgeschnitten mit …) |
| `Ellipse.navigation-status-dot` | Status-Punkt 10 px, gefüllt; mit `.disconnected` als Ring |

### Einstellungszeile (`Styles/SettingsRow.axaml`)

Zeile für Einstellungsseiten: Bezeichnung links, Bedienelement rechts (Spalten `*,Auto` lokal setzen).

| Klasse | Beschreibung |
|---|---|
| `Border.settings-row-divider` | Trennlinie zwischen Zeilen (nicht nach der letzten), 16 px Abstand oben/unten |
| `Grid.settings-row` | Zeile, oben ausgerichtet, 16 px Spaltenabstand |
| `TextBlock.settings-row-label` | Bezeichnung (Body, Primary) |
| `TextBlock.settings-row-description` | Optionale Beschreibung unter der Bezeichnung (FontSizeSmall, TextMuted) — nur verwenden, wenn sie etwas hinzufügt |

### Border

| Klasse | Beschreibung |
|---|---|
| `card` | Weißer Card-Rahmen mit Border |
| `card-dark` | Dunkle Card (Primary) |
| `card-error` | Rote Card (Error) |
| `card-success` | Grüne Card (Success) |

### ProgressBar

| Klasse | Beschreibung |
|---|---|
| *(keine)* | Interactive/Petrol |
| `primary` | Primary |
| `green` | Sekundär/Grün |
| `success` | Success |
| `warning` | Warning |
| `error` | Error |
