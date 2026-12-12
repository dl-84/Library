# SearchableComboBox — Avalonia Auswahlfeld mit Suche

`ComboBox` mit Suchfeld im Aufklapper (Lupe, X zum Löschen). Die Liste wird beim Tippen gefiltert. Pfeil nach unten springt in die Liste, Pfeil nach oben am ersten Eintrag zurück in die Suche, Enter wählt den ersten Treffer.

---

## Einbinden

```xml
<!-- YourApp.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Controls\SearchableComboBox\SearchableComboBox.csproj" />
</ItemGroup>
```

```xml
<!-- YourView.axaml -->
xmlns:sc="using:Controls.SearchableComboBox"

<sc:SearchableComboBox ItemsSource="{Binding Clubs}"
                       SelectedItem="{Binding SelectedClub}"
                       Width="356" />
```

---

## Eigenschaften

| Eigenschaft          | Typ                  | Beschreibung                                                                        |
| -------------------- | -------------------- | ----------------------------------------------------------------------------------- |
| `SearchTextSelector` | `Func<object, string>?` | Liefert den Text eines Eintrags, in dem gesucht wird. Standard: `ToString()`.    |

Alle Eigenschaften der `ComboBox` gelten weiter. `MaxDropDownHeight` steht auf `240`.

Die Suche trennt die Eingabe an Leerzeichen. Ein Eintrag passt, wenn jeder Teil darin vorkommt (Groß-/Kleinschreibung egal).

```csharp
// Suche über "Nachname Vorname"
shooterComboBox.SearchTextSelector = item => item is ShooterModel shooter ? $"{shooter.Lastname} {shooter.Firstname}" : string.Empty;
```

---

## Abhängigkeiten

Nur Avalonia. Lupe und X-Symbol liegen in `Resources/Icons.axaml`. Farben und Ressourcen der `ComboBox` kommen aus dem Theme der App.
