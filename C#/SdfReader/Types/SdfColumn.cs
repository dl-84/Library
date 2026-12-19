using SdfReader.Enums;

namespace SdfReader.Types;

public class SdfColumn
{
    private const int ImageMaximumSize = 0x3FFFFFFF;

    private const int TextMaximumSize = 0x1FFFFFFF;

    public required string Name { get; init; }

    public required int Ordinal { get; init; }

    public required int Precision { get; init; }

    public required int Scale { get; init; }

    public int? Size =>
        Type switch
        {
            SdfColumnType.Binary or SdfColumnType.VarBinary => DeclaredSize,
            SdfColumnType.Image => ImageMaximumSize,
            SdfColumnType.NChar or SdfColumnType.NVarChar => DeclaredSize / 2,
            SdfColumnType.NText => TextMaximumSize,
            _ => null,
        };

    public required SdfColumnType Type { get; init; }

    internal int DeclaredSize { get; init; }

    internal int Position { get; init; }

    internal int FixedSize =>
        Type switch
        {
            SdfColumnType.BigInt
            or SdfColumnType.DateTime
            or SdfColumnType.Float
            or SdfColumnType.Money
            or SdfColumnType.RowVersion => 8,
            SdfColumnType.Binary or SdfColumnType.NChar => DeclaredSize != 0 ? DeclaredSize : 1,
            SdfColumnType.Int or SdfColumnType.Real => 4,
            SdfColumnType.Numeric => 19,
            SdfColumnType.SmallInt => 2,
            SdfColumnType.TinyInt => 1,
            SdfColumnType.UniqueIdentifier => 16,
            _ => DeclaredSize != 0 ? DeclaredSize : 4,
        };

    internal bool IsBit => Type == SdfColumnType.Bit;

    internal bool IsLob => Type is SdfColumnType.Image or SdfColumnType.NText;

    internal bool IsVariableLength =>
        Type is SdfColumnType.Image or SdfColumnType.NText or SdfColumnType.NVarChar or SdfColumnType.VarBinary;
}
