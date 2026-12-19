namespace SdfReader.Dtos;

internal class CatalogFieldDto(int columnId, int size, byte tableId)
{
    public int ColumnId { get; } = columnId;

    public int Size { get; } = size;

    public byte TableId { get; } = tableId;
}
