using System;
using System.Collections.Generic;
using System.Globalization;

namespace SdfReader.Types;

public class SdfRow
{
    private readonly IReadOnlyDictionary<string, int> _columnIndexes;

    private readonly object?[] _values;

    internal SdfRow(IReadOnlyDictionary<string, int> columnIndexes, object?[] values)
    {
        _columnIndexes = columnIndexes;
        _values = values;
    }

    public object? this[string columnName] => _values[GetIndex(columnName)];

    public T? Get<T>(string columnName)
    {
        object? value = this[columnName];

        if (value is null)
        {
            return default;
        }

        if (value is T typed)
        {
            return typed;
        }

        Type target = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);

        return (T)Convert.ChangeType(value, target, CultureInfo.InvariantCulture);
    }

    public bool IsNull(string columnName) => this[columnName] is null;

    private int GetIndex(string columnName)
    {
        if (!_columnIndexes.TryGetValue(columnName, out int index))
        {
            throw new ArgumentException($"No column named '{columnName}'.", nameof(columnName));
        }

        return index;
    }
}
