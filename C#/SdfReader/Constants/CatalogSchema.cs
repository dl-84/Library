using System.Linq;
using SdfReader.Dtos;

namespace SdfReader.Constants;

internal static class CatalogSchema
{
    public const int BitRegionLength = 2;

    public const int ColumnPositionColumnId = 21;

    public const int ColumnPrecisionColumnId = 15;

    public const int ColumnScaleColumnId = 16;

    public const int ColumnSizeColumnId = 14;

    public const byte ColumnTableId = 4;

    public const int ColumnTypeColumnId = 13;

    public const byte CommonTableId = 255;

    public const byte ConstraintTableId = 8;

    public const byte IndexTableId = 2;

    public const int ObjectNameColumnId = 2;

    public const int ObjectOrdinalColumnId = 5;

    public const int ObjectOwnerColumnId = 1;

    public const int ObjectTypeColumnId = 0;

    public const int PresenceLength = 5;

    public const int RowHeaderLength = 4;

    public const int TablePageIdColumnId = 7;

    public const byte TableTableId = 1;

    public const int VariableColumnCount = 10;

    public static readonly CatalogFieldDto[] FixedFields =
    [
        new(ObjectTypeColumnId, 2, CommonTableId),
        new(4, 8, CommonTableId),
        new(ObjectOrdinalColumnId, 2, CommonTableId),
        new(6, 4, CommonTableId),
        new(TablePageIdColumnId, 4, TableTableId),
        new(8, 4, TableTableId),
        new(9, 2, TableTableId),
        new(10, 4, TableTableId),
        new(ColumnTypeColumnId, 2, ColumnTableId),
        new(ColumnSizeColumnId, 2, ColumnTableId),
        new(ColumnPrecisionColumnId, 1, ColumnTableId),
        new(ColumnScaleColumnId, 1, ColumnTableId),
        new(20, 2, ColumnTableId),
        new(ColumnPositionColumnId, 2, ColumnTableId),
        new(24, 4, IndexTableId),
        new(27, 2, IndexTableId),
        new(30, 4, ConstraintTableId),
        new(34, 4, ConstraintTableId),
        new(35, 4, ConstraintTableId),
    ];

    public static readonly int FixedRegionEnd =
        RowHeaderLength + PresenceLength + BitRegionLength + FixedFields.Sum(field => field.Size);
}
