using SdfReader.Services;

namespace SdfReader.Dtos;

internal class CatalogRowDto
{
    public ushort? ColumnPosition { get; set; }

    public byte? ColumnPrecision { get; set; }

    public byte? ColumnScale { get; set; }

    public ushort? ColumnSize { get; set; }

    public ushort? ColumnType { get; set; }

    public required CatalogRowKind Kind { get; init; }

    public string? Name { get; set; }

    public ushort? ObjectOrdinal { get; set; }

    public string? Owner { get; set; }

    public uint? TablePageId { get; set; }
}
