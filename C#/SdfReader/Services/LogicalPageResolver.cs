using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using SdfReader.Constants;

namespace SdfReader.Services;

internal sealed class LogicalPageResolver
{
    private readonly Dictionary<uint, int> _physicalPages = [];

    public LogicalPageResolver(PageStorage storage)
    {
        Build(storage);
    }

    public bool TryResolve(uint logicalPageId, out int physicalPage) =>
        _physicalPages.TryGetValue(logicalPageId, out physicalPage);

    private static bool PageMatches(byte[] page, byte expectedType, uint expectedLogicalPageId) =>
        page[SdfFormat.PageTypeOffset] == expectedType
        && (
            BinaryPrimitives.ReadUInt32LittleEndian(page.AsSpan(SdfFormat.LogicalPageIdOffset))
            & SdfFormat.LogicalPageIdMask
        ) == expectedLogicalPageId;

    private void Build(PageStorage storage)
    {
        byte[] header = storage.ReadPage(0);
        uint mapAPage = BinaryPrimitives.ReadUInt32LittleEndian(header.AsSpan(SdfFormat.HeaderMapAPageOffset));

        if (mapAPage >= storage.PageCount)
        {
            return;
        }

        byte[] mapA = storage.ReadPage((int)mapAPage);

        if (!PageMatches(mapA, SdfFormat.MapAPageType, SdfFormat.MapAPageLogicalId))
        {
            throw new InvalidDataException("The header does not point to a valid map page.");
        }

        _physicalPages[SdfFormat.MapAPageLogicalId] = (int)mapAPage;

        uint firstMapB = PackedSlots.Read(mapA, SdfFormat.MapAPageDataOffset, 0);

        if (
            firstMapB == 0
            || firstMapB >= storage.PageCount
            || !PageMatches(storage.ReadPage((int)firstMapB), SdfFormat.MapBPageType, SdfFormat.MapBPageLogicalId)
        )
        {
            throw new InvalidDataException("The first map page does not point to a valid second-level map page.");
        }

        _physicalPages[SdfFormat.MapBPageLogicalId] = (int)firstMapB;
        ReadRange(storage, (int)firstMapB, SdfFormat.MapBRangeFirstLogicalId);

        uint rangeStart = SdfFormat.MapBRangeFirstLogicalId + SdfFormat.MapBRangeLogicalIdSpan;

        for (int slotIndex = 1; ; slotIndex++)
        {
            int wordOffset =
                SdfFormat.MapAPageDataOffset + (slotIndex / SdfFormat.PackedSlotsPerWord * SdfFormat.PackedWordBytes);

            if (wordOffset + SdfFormat.PackedWordBytes > mapA.Length)
            {
                break;
            }

            uint mapB = PackedSlots.Read(mapA, SdfFormat.MapAPageDataOffset, slotIndex);

            if (mapB != 0 && mapB < storage.PageCount)
            {
                ReadRange(storage, (int)mapB, rangeStart);
            }

            rangeStart += SdfFormat.MapBRangeLogicalIdSpan;
        }
    }

    private void ReadRange(PageStorage storage, int mapBPage, uint rangeStart)
    {
        byte[] mapB = storage.ReadPage(mapBPage);

        for (int slotIndex = 0; slotIndex < SdfFormat.MapBRangeLogicalIdSpan; slotIndex++)
        {
            uint physicalPage = PackedSlots.Read(mapB, SdfFormat.MapBPageDataOffset, slotIndex);

            if (physicalPage != 0 && physicalPage < storage.PageCount)
            {
                _physicalPages[rangeStart + (uint)slotIndex] = (int)physicalPage;
            }
        }
    }
}
