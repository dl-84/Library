# LicenseView — Avalonia Lizenzansicht

Control zur Anzeige von Anwendungs- und NuGet-Paketlizenzen in zwei Reitern (z.B. „Anwendung" und „Drittanbieter"). Jedes Paket ist eine Zeile im Stil der Einstellungsseiten: links Name und Copyright, rechts Version, Lizenztyp und Link. Klick auf einen Lizenztyp ohne URL löst das Event `LicenseContentRequested` aus, um den Lizenztext anderweitig anzuzeigen.

Farben kommen automatisch aus dem Theme via `DynamicResource` — keine Brush-Properties nötig.

---

## Einbinden

### 1. Projektreferenz hinzufügen

```xml
<!-- YourApp.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Controls\LicenseView\LicenseView.csproj" />
</ItemGroup>
```

### 2. Namespace importieren

```xml
<!-- YourView.axaml -->
xmlns:lt="using:Controls.LicenseView"
```

### 3. Control einsetzen

```xml
<lt:LicenseViewControl ApplicationHeader="{Binding ApplicationHeader}"
                        ApplicationItems="{Binding ApplicationPackages}"
                        LicenseContentRequested="OnLicenseContentRequested"
                        ThirdPartyHeader="{Binding ThirdPartyHeader}"
                        ThirdPartyItems="{Binding ThirdPartyPackages}" />
```

### 4. Event behandeln

```csharp
private void OnLicenseContentRequested(object? sender, string content)
{
    // content enthält den Lizenztext der angeklickten Zeile
}
```

---

## Eigenschaften

| Property | Typ | Beschreibung |
|---|---|---|
| `ApplicationHeader` | `string?` | Text des ersten Reiters (z.B. „Anwendung") |
| `ApplicationItems` | `IEnumerable<PackageModel>?` | Pakete der Anwendung selbst |
| `ThirdPartyHeader` | `string?` | Text des zweiten Reiters (z.B. „Drittanbieter") |
| `ThirdPartyItems` | `IEnumerable<PackageModel>?` | Drittanbieter-Pakete |

---

## Events

| Event | Argument | Beschreibung |
|---|---|---|
| `LicenseContentRequested` | `string` | Wird ausgelöst wenn ein Lizenztyp ohne URL geklickt wird; Argument ist der Lizenztext |

---

## Datenmodell

```csharp
// Controls.LicenseView.PackageModel
PackageModel
{
    string Name
    string Version
    string LicenseType
    string? LicenseUrl
    string? LicenseContent
}
```

---

## Theme-Ressourcen

Das Control liest folgende Keys via `DynamicResource` aus dem Theme:

| Key | Verwendung |
|---|---|
| `InteractiveBrush` | Link-Symbol |
| `TextPrimaryBrush` | Version |

Außerdem nutzt es die Theme-Styles `TabControl`, `tab-header`, `settings-row`, `settings-row-divider`, `settings-row-label`, `settings-row-description` und `table-link`.
