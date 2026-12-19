namespace SdfReader.Dtos;

internal class RowFragmentDto
{
    public required byte[] Bytes { get; init; }

    public required uint ContinuationLogicalPageId { get; init; }

    public required int ContinuationSlotIndex { get; init; }

    public required bool HasContinuation { get; init; }

    public required bool IsFirstFragment { get; init; }

    public required int SlotIndex { get; init; }
}
