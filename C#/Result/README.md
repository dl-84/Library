# Result

Eine schlanke C#-Bibliothek für das Result-Pattern. Operationen, die fehlschlagen können, geben anstelle von Exceptions ein `Result<TValue, TError>` zurück — der Fehlerfall wird dadurch im Typsystem sichtbar und muss zwingend behandelt werden.

---

## Typen

### `Result<TValue, TError>`

Repräsentiert das Ergebnis einer Operation, die entweder einen Erfolgswert (`TValue`) oder einen Fehlerwert (`Error<TError>`) enthält.

### `Error<T>`

Ein Wrapper, der den Fehlerfall explizit kennzeichnet. Wird als zweiter Typparameter in `Result<TValue, TError>` eingesetzt — `TError` beschreibt den inneren Typ des Fehlers.

---

## Einbindung

```xml
<!-- YourApp.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Result\Result.csproj" />
</ItemGroup>
```

```csharp
using Result;
```

---

## Grundlegende Verwendung

### Erfolg zurückgeben

```csharp
public Result<User, string> FindUser(int id)
{
    User? user = database.Find(id);

    if (user == null)
    {
        return new Error<string>($"Kein Benutzer mit ID {id} gefunden.");
    }

    return user;
}
```

### Ergebnis auswerten mit `Match`

`Match` erzwingt die Behandlung beider Fälle. Beide Zweige müssen denselben Rückgabetyp haben.

```csharp
string message = FindUser(42).Match(
    user    => $"Gefunden: {user.Name}",
    error   => $"Fehler: {error.Value}"
);
```

---

## Fehler prüfen ohne Match

Für einfache Fallunterscheidungen steht `IsError` zur Verfügung. Der Zugriff auf den Wert selbst ist nur über `Match` möglich.

```csharp
Result<User, string> result = FindUser(42);

if (result.IsError)
{
    // Fehlerbehandlung
}
```

---

## Implizite Konvertierungen

Rückgabewerte lassen sich direkt zurückgeben — ohne explizites Wrappen:

```csharp
// Erfolgswert
return user;

// Fehlerwert
return new Error<string>("Nicht gefunden.");
```

Da C# keine Konversionsketten unterstützt, muss `Error<T>` explizit erzeugt werden — eine direkte Rückgabe des Rohwerts als Fehler ist nicht möglich.
