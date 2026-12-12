# TimeInput — Avalonia Uhrzeit-Eingabe

Label + Textfeld (`HH:mm`, 24h) mit Uhr-Symbol. Ein Klick auf das Symbol öffnet ein Popup mit Stunde und Minute, die über Pfeile geändert werden.

---

## Einbinden

```xml
<!-- YourApp.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Controls\TimeInput\TimeInput.csproj" />
</ItemGroup>
```

```xml
<!-- YourView.axaml -->
xmlns:ti="using:Controls.TimeInput"

<ti:TimeInputControl IsRequired="True"
                     Label="Uhrzeit"
                     Time="{Binding Time}" />
```

---

## Eigenschaften

| Eigenschaft  | Typ         | Beschreibung                                          |
| ------------ | ----------- | ----------------------------------------------------- |
| `Label`      | `string?`   | Beschriftung über dem Feld                            |
| `IsRequired` | `bool`      | Zeigt ein `*` hinter dem Label                        |
| `Time`       | `TimeOnly?` | Aktuelle Uhrzeit, `null` bei leerer oder ungültiger Eingabe |

Das Control erwartet das Lagoon-Theme (`label`, `required-marker`, `icon-action`).
