# SelectDialog — Avalonia Auswahl-Dialog

Modaler Dialog zur Auswahl eines Werts aus einer Liste. Zeigt Titel, optionalen rechtsbündigen Hinweistext, Label und Dropdown. Der Bestätigen-Button ist deaktiviert, solange nichts ausgewählt ist. Höhe passt sich automatisch dem Inhalt an, Breite ist fest (480 px).

Farben kommen automatisch aus dem Theme via `DynamicResource` — keine Brush-Properties nötig.

---

## Einbinden

### 1. Projektreferenz hinzufügen

```xml
<!-- YourApp.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Controls\SelectDialog\SelectDialog.csproj" />
</ItemGroup>
```

### 2. Namespace importieren

```csharp
using Controls.SelectDialog;
```

### 3. Dialog öffnen

```csharp
SelectDialog dialog = new()
{
    DialogTitle = "Verein zuweisen",
    Hint = "3 Schützen ausgewählt",
    Label = "Verein",
    Options = clubNames,
    SubmitIcon = saveIcon,
    SubmitText = "Zuordnen",
};

bool? result = await dialog.ShowDialog<bool?>(window);

if (result is true && dialog.SelectedItem is string clubName)
{
    // clubName zuweisen
}
```

---

## Eigenschaften

| Property | Typ | Beschreibung |
|---|---|---|
| `DialogTitle` | `string?` | Titeltext im Header |
| `Hint` | `string?` | Optionaler rechtsbündiger Hinweistext über dem Label (z.B. Anzahl Auswahl); ausgeblendet wenn `null` |
| `Label` | `string?` | Beschriftung über dem Dropdown |
| `Options` | `IEnumerable?` | Auswahlwerte des Dropdowns |
| `SelectedItem` | `object?` | Ausgewählter Wert, nach dem Dialog lesbar |
| `SubmitIcon` | `Geometry?` | Icon des Bestätigen-Buttons |
| `SubmitText` | `string?` | Beschriftung des Bestätigen-Buttons |

---

## Theme-Ressourcen

Das Control liest folgende Keys via `DynamicResource` aus dem Theme:

| Key | Verwendung |
|---|---|
| `SurfaceBrush` | Dialog-Hintergrund und Header-Hintergrund |
| `BorderLightBrush` | Trennlinie zwischen Header und Inhalt |
| `CornerRadiusMedium` | Rundung der Dialog-Ecken |
| `SpacingMedium` | Abstand im Button-Bereich |

Außerdem nutzt es die Theme-Styles `h4`, `secondary`, `label`, `icon-action` und das Control `IconButtonControl`.
