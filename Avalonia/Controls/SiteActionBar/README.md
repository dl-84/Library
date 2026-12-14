# SiteActionBar — Avalonia Such- und Aktionsleiste

Suchfeld (mit Clear-Icon) + Knöpfe als eine Einheit, für die Kopfzeile über Tabellen-/Listenseiten. Reihenfolge: Add, Zusatzaktion, Edit, Delete, Refresh. Refresh ist immer sichtbar und ein reiner Symbol-Knopf; sein Symbol dreht sich beim Klick mindestens einmal und so lange, bis `RefreshStartedEventArgs.Loading` fertig ist (der Knopf ist in dieser Zeit deaktiviert), die übrigen haben Symbol und Text. Die Knöpfe nutzen die Button-Klassen des Themes (`outline`, `danger`, `icon`, `button-content`, `button-icon`).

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
| `AddText`, `EditText`, `DeleteText`, `SecondaryActionText` | `string?` | Beschriftung des jeweiligen Knopfs |
| `RefreshTooltip` | `string?` | Tooltip des Refresh-Knopfs |
| `IsActionEnabled` | `bool` | Steuert `IsEnabled` von Edit- und Delete-Knopf (Default: `false`) |
| `IsAddVisible` | `bool` | Steuert `IsVisible` des Add-Knopfs (Default: `true`) |
| `IsDeleteEnabled` | `bool` | Zusätzliche Bedingung für den Delete-Knopf, z.B. wenn die Auswahl aus einem anderen Grund nicht löschbar ist (Default: `true`) |
| `IsDeleteVisible` | `bool` | Steuert `IsVisible` des Delete-Knopfs (Default: `true`) |
| `IsEditVisible` | `bool` | Steuert `IsVisible` des Edit-Knopfs (Default: `true`) |
| `IsSecondaryActionVisible` | `bool` | Zusatzaktion anzeigen (Default: `false`); ohne sichtbaren Add-Knopf ist sie gefüllt |
| `IsSecondaryActionEnabled` | `bool` | Steuert `IsEnabled` der Zusatzaktion (Default: `false`) |
| `SecondaryActionIcon` | `Geometry?` | Symbol der Zusatzaktion |

## Events

| Event | Beschreibung |
|---|---|
| `AddRequested` | Add-Icon geklickt |
| `EditRequested` | Edit-Icon geklickt |
| `DeleteRequested` | Delete-Icon geklickt |
| `RefreshRequested` | Refresh-Icon geklickt |

Der Clear-Button im Suchfeld wird intern behandelt (setzt `SearchText` auf `null`), erzeugt kein eigenes Event.
