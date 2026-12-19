using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using SdfReader.Constants;

namespace SdfReader.Services;

internal static class SpaceMapReader
{
    public static List<int> ReadHeapPages(PageStorage storage, LogicalPageResolver resolver, uint rootLogicalPageId)
    {
        List<int> heapPages = [];

        if (!resolver.TryResolve(rootLogicalPageId, out int rootPage))
        {
            return heapPages;
        }

        byte[] root = storage.ReadPage(rootPage);

        if (root[SdfFormat.PageTypeOffset] != SdfFormat.TableRootPageType)
        {
            return heapPages;
        }

        foreach (uint logicalPageId in ReadLogicalPageIds(storage, resolver, root))
        {
            if (resolver.TryResolve(logicalPageId, out int heapPage))
            {
                heapPages.Add(heapPage);
            }
        }

        return heapPages;
    }

    private static List<uint> ReadIndirectLogicalPageIds(
        PageStorage storage,
        LogicalPageResolver resolver,
        byte[] root,
        int slotBase,
        int slotRegionEnd
    )
    {
        List<uint> logicalPageIds = [];

        for (int groupIndex = 0; groupIndex < SdfFormat.SpaceMapIndirectGroupCount; groupIndex++)
        {
            int wordOffset = slotBase + (groupIndex / SdfFormat.PackedSlotsPerWord * SdfFormat.PackedWordBytes);

            if (wordOffset + SdfFormat.PackedWordBytes > slotRegionEnd)
            {
                break;
            }

            uint bitmapLogicalPageId = PackedSlots.Read(root, slotBase, groupIndex);

            if (bitmapLogicalPageId == 0 || !resolver.TryResolve(bitmapLogicalPageId, out int bitmapPage))
            {
                continue;
            }

            byte[] bitmap = storage.ReadPage(bitmapPage);

            if ((bitmap[SdfFormat.PageTypeOffset] & SdfFormat.PageTypeMask) != SdfFormat.BitmapPageType)
            {
                continue;
            }

            ushort firstSet = BinaryPrimitives.ReadUInt16LittleEndian(bitmap.AsSpan(SdfFormat.BitmapFirstSetOffset));
            ushort lastSet = BinaryPrimitives.ReadUInt16LittleEndian(bitmap.AsSpan(SdfFormat.BitmapLastSetOffset));

            for (int bit = firstSet; bit <= lastSet; bit++)
            {
                int byteOffset = SdfFormat.BitmapBitsOffset + (bit >> 3);

                if (byteOffset < bitmap.Length && ((bitmap[byteOffset] >> (bit & 7)) & SdfFormat.SingleBitMask) != 0)
                {
                    logicalPageIds.Add((uint)bit + (SdfFormat.SpaceMapIndirectGroupSpan * (uint)groupIndex));
                }
            }
        }

        return logicalPageIds;
    }

    private static List<uint> ReadLogicalPageIds(PageStorage storage, LogicalPageResolver resolver, byte[] root)
    {
        uint count = BinaryPrimitives.ReadUInt32LittleEndian(
            root.AsSpan(SdfFormat.SpaceMapBaseOffset + SdfFormat.SpaceMapCountOffset)
        );
        uint indirect = BinaryPrimitives.ReadUInt32LittleEndian(
            root.AsSpan(SdfFormat.SpaceMapBaseOffset + SdfFormat.SpaceMapIndirectFlagOffset)
        );
        int slotBase = SdfFormat.SpaceMapBaseOffset + SdfFormat.SpaceMapSlotsOffset;
        int slotRegionEnd = SdfFormat.SpaceMapBaseOffset + SdfFormat.SpaceMapStride;

        if (indirect != 0)
        {
            return ReadIndirectLogicalPageIds(storage, resolver, root, slotBase, slotRegionEnd);
        }

        List<uint> logicalPageIds = [];

        for (int slotIndex = 0; slotIndex < count; slotIndex++)
        {
            int wordOffset = slotBase + (slotIndex / SdfFormat.PackedSlotsPerWord * SdfFormat.PackedWordBytes);

            if (wordOffset + SdfFormat.PackedWordBytes > slotRegionEnd)
            {
                break;
            }

            uint logicalPageId = PackedSlots.Read(root, slotBase, slotIndex);

            if (logicalPageId != 0)
            {
                logicalPageIds.Add(logicalPageId);
            }
        }

        return logicalPageIds;
    }
}
