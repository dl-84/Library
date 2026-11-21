# IconButton — Avalonia Button mit Icon

Button mit Lucide-Icon vor dem Text. Erbt von `Button` und übernimmt alle Button-Styles des Themes (z.B. `blue`, `danger`, Hover, `:disabled`). Größe, Strichstärke und Farbe des Icons kommen aus dem Lagoon-Theme (`button-content`, `button-icon`), die Icon-Geometrien aus dem `Icons`-Projekt.

---

## Einbinden

### 1. Projektreferenz hinzufügen

```xml
<!-- YourApp.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Controls\IconButton\IconButton.csproj" />
</ItemGroup>
```

### 2. Namespace importieren

```xml
<!-- YourView.axaml -->
xmlns:iconButton="using:Controls.IconButton"
```

### 3. Control einsetzen

```xml
<iconButton:IconButtonControl Classes="blue"
                              Command="{Binding ConnectCommand}"
                              Icon="{DynamicResource PlugOutlineIcon}"
                              Text="Verbinden" />

<iconButton:IconButtonControl Classes="danger"
                              Command="{Binding DisconnectCommand}"
                              Icon="{DynamicResource UnplugOutlineIcon}"
                              Text="Trennen" />
```

---

## Eigenschaften

| Property | Typ | Beschreibung |
|---|---|---|
| `Icon` | `Geometry?` | Icon vor dem Text, z.B. `{DynamicResource SaveOutlineIcon}` — ohne Icon wird nur der Text angezeigt |
| `Text` | `string?` | Beschriftung des Buttons |

Alle weiteren Eigenschaften (`Command`, `Classes`, `IsEnabled`, …) stammen von `Button`.

---

## Theme-Ressourcen

| Selektor | Verwendung |
|---|---|
| `Button StackPanel.button-content` | Anordnung von Icon und Text (zentriert, Abstand `SpacingSmall`) |
| `Button StackPanel.button-content > TextBlock` | Schrift des Textes (Farbe = `Foreground` des Buttons) |
| `Button Viewbox.button-icon` | Icon-Größe (18 px) |
| `Button Viewbox.button-icon > Path` | Strich des Icons (Lucide 24×24, Stärke 2, Farbe = `Foreground` des Buttons) |
