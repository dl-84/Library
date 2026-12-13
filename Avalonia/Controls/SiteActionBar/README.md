# SiteActionBar — Avalonia Such- und Aktionsleiste

Suchfeld (mit Clear-Icon) + Knöpfe (Symbol und Text) als eine Einheit, für die Kopfzeile über Tabellen-/Listenseiten. Reihenfolge: Add, Zusatzaktion, Edit, Delete, Refresh. Die Knöpfe nutzen die Button-Klassen des Themes (`outline`, `danger`, `button-content`, `button-icon`).

---

## Einbinden

### 1. Projektreferenz hinzufügen

```xml
<!-- YourApp.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Controls\SiteActionBar\SiteActionBar.csproj" />
</ItemGroup>
```

### 2. Namespace importieren

```xml
<!-- YourView.axaml -->
xmlns:sab="using:Controls.SiteActionBar"
```

### 3. Control einsetzen

```xml
<sab:SiteActionBarControl SearchText="{Binding SearchText}"
                          SearchPlaceholder="{loc:Localization Search}"
                          IsActionEnabled="{Binding IsShooterSelected}"
                          AddText="{loc:Localization Add}"
                          EditText="{loc:Localization Edit}"
                          DeleteText="{loc:Localization Delete}"
                          AddRequested="OnAddIconPressed"
                          EditRequested="OnEditIconPressed"
                          DeleteRequested="OnDeleteIconPressed" />
```

Code-behind-Handler nehmen `(object? sender, EventArgs e)` entgegen.

---

## Eigenschaften

| Property | Typ | Beschreibung |
|---|---|---|
| `SearchText` | `string?` | Sucheingabe (Two-Way bindbar) |
| `SearchPlaceholder` | `string?` | Platzhaltertext im Suchfeld |
| `AddText`, `EditText`, `DeleteText`, `RefreshText`, `SecondaryActionText` | `string?` | Beschriftung des jeweiligen Knopfs |
| `IsActionEnabled` | `bool` | Steuert `IsEnabled` von Edit- und Delete-Knopf (Default: `false`) |
| `IsAddVisible` | `bool` | Steuert `IsVisible` des Add-Knopfs (Default: `true`) |
| `IsDeleteEnabled` | `bool` | Zusätzliche Bedingung für den Delete-Knopf, z.B. wenn die Auswahl aus einem anderen Grund nicht löschbar ist (Default: `true`) |
| `IsDeleteVisible` | `bool` | Steuert `IsVisible` des Delete-Knopfs (Default: `true`) |
| `IsEditVisible` | `bool` | Steuert `IsVisible` des Edit-Knopfs (Default: `true`) |
| `IsRefreshVisible` | `bool` | Steuert `IsVisible` des Refresh-Knopfs (Default: `false`) |
| `IsSecondaryActionVisible` | `bool` | Zusatzaktion anzeigen (Default: `false`); ohne sichtbaren Add-Knopf ist sie gefüllt |
| `IsSecondaryActionEnabled` | `bool` | Steuert `IsEnabled` der Zusatzaktion (Default: `false`) |
| `SecondaryActionIcon` | `Geometry?` | Symbol der Zusatzaktion |

## Events

| Event | Beschreibung |
|---|---|
| `AddRequested` | Add-Icon geklickt |
| `EditRequested` | Edit-Icon geklickt |
| `DeleteRequested` | Delete-Icon geklickt |

Der Clear-Button im Suchfeld wird intern behandelt (setzt `SearchText` auf `null`), erzeugt kein eigenes Event.
