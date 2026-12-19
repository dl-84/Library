# Icons — Avalonia Icon-Geometrien

Stellt wiederverwendbare Lucide-Icons als `StreamGeometry`-Ressourcen bereit. Geometrien sind reine Formdaten und damit theme-unabhängig — Strichstärke und Farbe (normal, Hover, gedimmt bei `:disabled`) kommen über die `Border.icon-action`-Klasse aus dem Lagoon-Theme.

---

## Quelle der Icons

Alle Icons stammen ausschließlich aus **[Lucide](https://lucide.dev)** (Lizenz: ISC), aktuell abgeglichen mit **`lucide-static` 1.77.0**.

Offizielle SVGs:

- Übersicht und Suche: <https://lucide.dev/icons>
- Rohdatei pro Icon: `https://unpkg.com/lucide-static@<version>/icons/<name>.svg`, z.B. <https://unpkg.com/lucide-static@1.77.0/icons/keyboard.svg>

Regeln:

- Pfaddaten **immer aus dem offiziellen SVG übernehmen**, nie aus dem Gedächtnis oder aus Drittquellen nachzeichnen.
- Mehrere `<path>`-Elemente mit Leerzeichen zu einer `StreamGeometry` verketten. Beginnt ein Pfad mit relativem `m`, als absolutes `M` übernehmen.
- `<rect>` und `<circle>` exakt in Pfad-Syntax umrechnen (Rechteck mit `A`-Bögen für `rx`, Kreis als zwei Halbbögen `A r,r 0 1 0`).
- Lucide-Icons sind Linien-Icons (24×24, `stroke-width` 2, runde Kappen) und werden als `Path` mit `Stroke` dargestellt, nicht als `PathIcon` mit `Fill`.
- Nach dem Einfügen gegen das Original prüfen (z.B. beide SVGs mit `rsvg-convert` rendern und vergleichen).

Andere Icon-Sets (z.B. Font Awesome) werden nicht verwendet.

### Lizenz

Die offizielle Lucide-Lizenz liegt als `LICENSE` im Projekt (ISC, plus MIT für die aus Feather übernommenen Icons) und ist als Ressource eingebettet. Apps zeigen sie über `Icons.LicenseContent`, `Icons.LicenseType` und `Icons.LucideVersion` auf ihrer Lizenzseite an.

Beim Wechsel auf eine neue Lucide-Version: `LICENSE` von `https://unpkg.com/lucide-static@<version>/LICENSE` neu holen und `LucideVersion` in `Icons.cs` sowie die Version oben anpassen.

---

## Einbinden

### 1. Projektreferenz hinzufügen

```xml
<!-- YourApp.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Controls\Icons\Icons.csproj" />
</ItemGroup>
```

### 2. In App.axaml registrieren

```xml
<!-- App.axaml -->
<Application xmlns:icons="using:Controls.Icons" ...>
    <Application.Styles>
        <FluentTheme />
        <themes:Lagoon />
        <icons:Icons />
    </Application.Styles>
</Application>
```

Danach stehen die Geometrien app-weit als `StaticResource` zur Verfügung — keine erneute Einbindung pro View nötig.

### 3. Icon einsetzen

```xml
<Border Classes="icon-action"
        Padding="6"
        PointerPressed="OnEditIconPressed">
    <Path Data="{DynamicResource PencilOutlineIcon}"
          Height="16"
          Width="16" />
</Border>
```

Ohne die `icon-action`-Klasse (aus dem Lagoon-Theme) hat der `Path` keinen `Stroke` und bleibt unsichtbar.

---

## Verfügbare Geometrien

| Resource Key | Lucide-Icon |
|---|---|
| `ArrowDownOutlineIcon` | [`arrow-down`](https://lucide.dev/icons/arrow-down) |
| `ArrowDownUpOutlineIcon` | [`arrow-down-up`](https://lucide.dev/icons/arrow-down-up) |
| `ArrowLeftOutlineIcon` | [`arrow-left`](https://lucide.dev/icons/arrow-left) |
| `ArrowUpOutlineIcon` | [`arrow-up`](https://lucide.dev/icons/arrow-up) |
| `AsteriskOutlineIcon` | [`asterisk`](https://lucide.dev/icons/asterisk) |
| `ChartLineOutlineIcon` | [`chart-line`](https://lucide.dev/icons/chart-line) |
| `CheckOutlineIcon` | [`check`](https://lucide.dev/icons/check) |
| `ChevronDownOutlineIcon` | [`chevron-down`](https://lucide.dev/icons/chevron-down) |
| `ChevronRightOutlineIcon` | [`chevron-right`](https://lucide.dev/icons/chevron-right) |
| `CircleCheckOutlineIcon` | [`circle-check`](https://lucide.dev/icons/circle-check) |
| `CopyrightOutlineIcon` | [`copyright`](https://lucide.dev/icons/copyright) |
| `DatabaseOutlineIcon` | [`database`](https://lucide.dev/icons/database) |
| `DatabaseZapOutlineIcon` | [`database-zap`](https://lucide.dev/icons/database-zap) |
| `FileTextOutlineIcon` | [`file-text`](https://lucide.dev/icons/file-text) |
| `FileXOutlineIcon` | [`file-x`](https://lucide.dev/icons/file-x) |
| `FolderOpenOutlineIcon` | [`folder-open`](https://lucide.dev/icons/folder-open) |
| `FunnelOutlineIcon` | [`funnel`](https://lucide.dev/icons/funnel) |
| `GaugeOutlineIcon` | [`gauge`](https://lucide.dev/icons/gauge) |
| `InfoOutlineIcon` | [`info`](https://lucide.dev/icons/info) |
| `KeyboardOutlineIcon` | [`keyboard`](https://lucide.dev/icons/keyboard) |
| `LogOutOutlineIcon` | [`log-out`](https://lucide.dev/icons/log-out) |
| `Minimize2OutlineIcon` | [`minimize-2`](https://lucide.dev/icons/minimize-2) |
| `MonitorActivityOutlineIcon` | [`monitor-activity`](https://lucide.dev/icons/monitor-activity) |
| `NetworkOutlineIcon` | [`network`](https://lucide.dev/icons/network) |
| `PencilOutlineIcon` | [`pencil`](https://lucide.dev/icons/pencil) |
| `PlayOutlineIcon` | [`play`](https://lucide.dev/icons/play) |
| `PlugOutlineIcon` | [`plug`](https://lucide.dev/icons/plug) |
| `PlusOutlineIcon` | [`plus`](https://lucide.dev/icons/plus) |
| `PowerOutlineIcon` | [`power`](https://lucide.dev/icons/power) |
| `RefreshCwOutlineIcon` | [`refresh-cw`](https://lucide.dev/icons/refresh-cw) |
| `RotateCcwOutlineIcon` | [`rotate-ccw`](https://lucide.dev/icons/rotate-ccw) |
| `SaveOutlineIcon` | [`save`](https://lucide.dev/icons/save) |
| `ScaleOutlineIcon` | [`scale`](https://lucide.dev/icons/scale) |
| `SearchOutlineIcon` | [`search`](https://lucide.dev/icons/search) |
| `SettingsOutlineIcon` | [`settings`](https://lucide.dev/icons/settings) |
| `SquareOutlineIcon` | [`square`](https://lucide.dev/icons/square) |
| `TargetOutlineIcon` | [`target`](https://lucide.dev/icons/target) |
| `TrashOutlineIcon` | [`trash-2`](https://lucide.dev/icons/trash-2) |
| `TriangleAlertOutlineIcon` | [`triangle-alert`](https://lucide.dev/icons/triangle-alert) |
| `TrophyOutlineIcon` | [`trophy`](https://lucide.dev/icons/trophy) |
| `UnplugOutlineIcon` | [`unplug`](https://lucide.dev/icons/unplug) |
| `UserOutlineIcon` | [`user`](https://lucide.dev/icons/user) |
| `UsersOutlineIcon` | [`users`](https://lucide.dev/icons/users) |
| `XOutlineIcon` | [`x`](https://lucide.dev/icons/x) |

Neue Icons ergänzen: offizielles Lucide-SVG laden (siehe [Quelle der Icons](#quelle-der-icons)) und die Pfaddaten als `<StreamGeometry x:Key="…OutlineIcon">` alphabetisch in `Icons.axaml` einfügen.

---

## Theme-Ressourcen

Die Geometrien selbst lesen keine Theme-Ressourcen. Der zugehörige `Border.icon-action`-Style (Lagoon-Theme) nutzt:

| Key | Verwendung |
|---|---|
| `InteractiveBrush` | Icon-Farbe im Normalzustand |
| `InteractiveHoverBrush` | Icon-Farbe bei Hover |
| `TextDisabledBrush` | Icon-Farbe bei `:disabled` |
