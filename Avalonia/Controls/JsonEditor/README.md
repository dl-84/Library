# JsonEditor — Avalonia JSON-Editor

Wrapper um AvaloniaEdit mit JSON-Syntax-Highlighting (TextMate, LightPlus-Theme), Zeilennummern und optionalem Read-only-Modus. Unterstützt Two-Way-Binding auf `Text` und meldet Änderungen über `IsModified`.

---

## Einbinden

### 1. Projektreferenz hinzufügen

```xml
<!-- YourApp.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Controls\JsonEditor\JsonEditor.csproj" />
</ItemGroup>
```

### 2. AvaloniaEdit-Styles einbinden

Pflicht in der `App.axaml` jeder App, die das Control verwendet. Ohne diese Zeile hat der `TextEditor` kein Template und bleibt leer — ohne Fehlermeldung.

```xml
<!-- App.axaml -->
<Application.Styles>
    <FluentTheme />
    <StyleInclude Source="avares://AvaloniaEdit/Themes/Fluent/AvaloniaEdit.xaml" />
</Application.Styles>
```

### 3. Namespace importieren

```xml
<!-- YourView.axaml -->
xmlns:editor="using:Controls.JsonEditor"
```

### 4. Control einsetzen

```xml
<editor:JsonEditorControl Text="{Binding JsonContent}"
                          IsReadOnly="False" />
```

### 5. Code-behind (optional)

```csharp
JsonEditorControl editor = new JsonEditorControl
{
    IsReadOnly = true,
    Text = jsonString,
};
```

---

## Eigenschaften

| Property | Typ | Bindung | Beschreibung |
|---|---|---|---|
| `Text` | `string` | Two-Way | JSON-Inhalt des Editors |
| `IsReadOnly` | `bool` | One-Way | Sperrt Bearbeitung wenn `true` |
| `IsModified` | `bool` | Read-only | `true` sobald Inhalt seit letztem Laden geändert wurde |

---

## Hinweise

- Hintergrundfarbe ist fest auf `White` gesetzt — passend zum LightPlus TextMate-Theme
- `IsModified` wird automatisch auf `false` zurückgesetzt wenn `Text` von außen gesetzt wird
- Undo-Stack wird beim externen Setzen von `Text` geleert (`MarkAsOriginalFile`)
