# SdfReader

Eine schlanke C#-Bibliothek zum **Lesen** von SQL-Server-Compact-Dateien (`.sdf`, bei DISAG auch `.flex`). Keine Abhängigkeiten außer .NET selbst, keine native Bibliothek, läuft auf macOS, Windows und Linux.

Die Bibliothek kennt das Dateiformat, nicht den Inhalt: Sie liefert Tabellen, Spalten und Zeilen. Das Abbilden auf eigene Modelle (Schützen, Vereine, …) macht die aufrufende Anwendung.

---

## Grenzen

- Nur lesen. Kein Schreiben, kein SQL, keine Indizes.
- Verschlüsselte Dateien (Kennwort) werden nicht unterstützt, `Open` liefert dann einen `SdfErrorDto` mit `SdfErrorType.Encrypted`.
- Getestet mit SQL CE 4.0. Die Versionen 3.0, 3.5 und 3.5 SP2 werden erkannt, sind aber nicht mit echten Dateien geprüft.
- `numeric`-Werte mit mehr als 28 Stellen passen nicht in ein `decimal` und lösen beim Lesen eine `InvalidDataException` aus.
- Es gibt keinen Seitencache. Jede Seite wird beim Zugriff neu aus der Datei gelesen, das Betriebssystem puffert.

---

## Typen

### `SdfDatabase`

Eine geöffnete Datenbank. `IDisposable`, hält die Datei geöffnet (lesend, andere Programme dürfen sie weiter nutzen).

| Mitglied | Inhalt |
|---|---|
| `SdfDatabase.Open(path)` | Öffnet die Datei, liefert `SdfOpenResult` |
| `FormatVersion` | `SdfFormatVersionType` der Datei |
| `Tables` | Namen aller Tabellen, nach Name sortiert |
| `GetTable(name)` | `SdfTable`, Name ohne Beachtung der Groß-/Kleinschreibung. Unbekannter Name: `ArgumentException` |

### `SdfTable`

| Mitglied | Inhalt |
|---|---|
| `Name` | Tabellenname |
| `Columns` | `IReadOnlyList<SdfColumn>` in Spaltenreihenfolge |
| `ReadRows()` | `IEnumerable<SdfRow>`, liest zeilenweise bei der Aufzählung |

### `SdfColumn`

`Name`, `Type` (`SdfColumnType`), `Ordinal`, `Size` (Zeichen bzw. Bytes, sonst `null`), `Precision`, `Scale`.

### `SdfRow`

| Mitglied | Inhalt |
|---|---|
| `row["Name"]` | Wert als `object?`, `null` bei NULL |
| `Get<T>("Name")` | Wert als `T`, bei NULL `default` |
| `IsNull("Name")` | `true` bei NULL |

Spaltennamen ohne Beachtung der Groß-/Kleinschreibung. Unbekannter Name: `ArgumentException`.

### Spaltentypen und .NET-Typen

| `SdfColumnType` | .NET |
|---|---|
| `TinyInt` | `byte` |
| `SmallInt` | `short` |
| `Int` | `int` |
| `BigInt` | `long` |
| `Bit` | `bool` |
| `Real` | `float` |
| `Float` | `double` |
| `Money`, `Numeric` | `decimal` |
| `DateTime` | `DateTime` |
| `UniqueIdentifier` | `Guid` |
| `NChar`, `NVarChar`, `NText` | `string` |
| `Binary`, `VarBinary`, `Image`, `RowVersion` | `byte[]` |

### `SdfOpenResult`

Union aus `SdfDatabase` oder `SdfErrorDto`.

### `SdfErrorDto`

`Kind` (`SdfErrorType`) und `Message`. Arten: `FileNotFound`, `NotSdfFile`, `Encrypted`, `Corrupt`, `Unreadable`.

---

## Einbindung

```xml
<!-- YourApp.csproj -->
<ItemGroup>
  <ProjectReference Include="..\SdfReader\SdfReader.csproj" />
</ItemGroup>
```

```csharp
using SdfReader;
using SdfReader.Dtos;
using SdfReader.Types;
```

---

## Verwendung

```csharp
switch (SdfDatabase.Open("/pfad/Wettkampf.flex"))
{
    case SdfDatabase database:
        using (database)
        {
            foreach (SdfRow row in database.GetTable("Shooters").ReadRows())
            {
                string? firstname = row.Get<string>("Firstname");
                DateTime? birthdate = row.Get<DateTime?>("Birthdate");
                int? clubId = row.Get<int?>("Club_Id");
            }
        }

        break;
    case SdfErrorDto error:
        ShowError(error.Message);
        break;
}
```

Beschädigte Dateien, die sich öffnen lassen, aber an einer Stelle unlesbar sind, lösen beim Aufzählen von `ReadRows()` eine `InvalidDataException` (oder `ArgumentException`, `IndexOutOfRangeException`) aus.

---

## Herkunft

Die Umsetzung folgt dem Leserteil von [sqlce](https://github.com/boykopovar/sqlce) (MIT). Lizenztext und Abweichungen stehen in `THIRD-PARTY-NOTICES.md`.
