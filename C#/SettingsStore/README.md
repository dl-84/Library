# SettingsStore

Eine schlanke C#-Bibliothek zum Laden, Prüfen und Speichern von Anwendungseinstellungen als JSON-Datei. Die gesamte App teilt sich **ein** Einstellungsobjekt — Änderungen sind sofort überall sichtbar, ohne Neuladen. Keine Abhängigkeiten außer .NET selbst.

---

## Typen

### `ISettingsStore<TSettings>` / `SettingsStore<TSettings>`

Hält das aktuelle Einstellungsobjekt (`Current`) und liest, schreibt und löscht die Einstellungsdatei. `TSettings` ist eine beliebige Klasse mit parameterlosem Konstruktor — ihre Standardwerte sind die Werkseinstellungen.

### `SettingsError`

Ein Fehler beim Lesen oder Prüfen: betroffene Eigenschaft (`PropertyName`), lesbare Meldung (`Message`) und der fehlerhafte Wert (`Value`).

### `SettingsReadResult`

Union aus `string` (Dateiinhalt) oder `SettingsError`.

### `SettingsValidationResult<TSettings>`

Union aus `TSettings` (gültige Einstellungen) oder `List<SettingsError>` (alle gefundenen Fehler).

---

## Einbindung

```xml
<!-- YourApp.csproj -->
<ItemGroup>
  <ProjectReference Include="..\SettingsStore\SettingsStore.csproj" />
</ItemGroup>
```

```csharp
using SettingsStore;
using SettingsStore.Services;
using SettingsStore.Types;
```

---

## Speicherort

Die Datei liegt unter `<AppData>/<AppName>/settings.json`. `AppName` ist der Name der laufenden Anwendung.

| Eigenschaft | Inhalt |
|---|---|
| `PathService.AppDataBase` | Ordner der Anwendung in AppData |
| `PathService.AppName` | Name der laufenden Anwendung |
| `PathService.SettingsFile` | Vollständiger Pfad der `settings.json` |

---

## Einstellungsmodell

Regeln stehen direkt am Modell — kein separates Schema.

```csharp
public class AppSettings
{
    [JsonRequired]
    [AllowedValues("de", "en")]
    public string Language { get; set; } = "de";

    [JsonRequired]
    [Range(1, 65535)]
    public int Port { get; set; } = 30169;

    [JsonRequired]
    public Receiver Receiver { get; init; } = new();
}
```

- `[JsonRequired]` — Eigenschaft muss in der Datei stehen
- DataAnnotations (`[Range]`, `[AllowedValues]`, …) — werden geprüft, auch in verschachtelten Objekten aus derselben Assembly
- Enums werden als Text gelesen und geschrieben (`"Udp"`, nicht `1`)
- Unbekannte Eigenschaften sind ein Fehler
- `null` ist nur bei nullable Eigenschaften erlaubt (`string?`)
- Groß-/Kleinschreibung der Eigenschaftsnamen ist egal

---

## Grundlegende Verwendung

### Beim Start laden

`Load` legt die Datei mit Standardwerten an, falls sie fehlt, liest und prüft sie. Bei Fehlern bleibt `Current` auf den Standardwerten, `content` enthält den Rohtext — z. B. für eine Fehlerseite mit Editor.

```csharp
SettingsStore<AppSettings> settingsStore = new();
List<SettingsError> errors = settingsStore.Load(out string content);

services.AddSingleton<ISettingsStore<AppSettings>>(settingsStore);
```

### Lesen und ändern

```csharp
int port = settingsStore.Current.Port;

settingsStore.Current.Port = 30170;
settingsStore.Save();
```

### Auf Änderungen reagieren

```csharp
settingsStore.Saved += settings => UpdateConnection(settings.Port);
```

---

## Rohtext und Prüfung

### Datei lesen mit `ReadRaw`

```csharp
switch (settingsStore.ReadRaw())
{
    case string content:
        ShowEditor(content);
        break;
    case SettingsError error:
        ShowError(error.Message);
        break;
}
```

### Text prüfen mit `ValidationService.Run`

Prüft einen Text, ohne ihn zu speichern — z. B. vor dem Speichern aus einem Editor mit `SaveRaw`.

```csharp
switch (ValidationService.Run<AppSettings>(editorContent))
{
    case AppSettings:
        settingsStore.SaveRaw(editorContent);
        break;
    case List<SettingsError> errors:
        ShowErrors(errors.Select(error => error.Message));
        break;
}
```

Beispielmeldungen:

```text
Receiver.Type: InvalidValue ('Udpp') — Valid: Tcp, Udp
Receiver.Port: The field Port must be between 1 and 65535.
```

Fehler der Annotationen werden alle auf einmal gemeldet. Strukturfehler im JSON (Syntax, falscher Typ, unbekannte Eigenschaft) kommen einzeln, da `System.Text.Json` beim ersten abbricht.

---

## Löschen

| Methode | Wirkung |
|---|---|
| `DeleteFile()` | Löscht die `settings.json` |
| `DeleteFolder()` | Löscht den gesamten Anwendungsordner in AppData — inklusive aller anderen Dateien darin |

Beide setzen `Current` auf die Standardwerte zurück, damit ein späteres `Save` keine alten Werte zurückschreibt.
