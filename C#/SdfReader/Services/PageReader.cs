using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using SdfReader.Constants;
using SdfReader.Dtos;

namespace SdfReader.Services;

internal static class PageReader
{
    public static byte GetOwnerObjectId(byte[] page) => page[SdfFormat.OwnerObjectIdOffset];

    public static bool IsDataPage(byte[] page) =>
        (page[SdfFormat.PageTypeOffset] & SdfFormat.PageTypeMask) == SdfFormat.DataPageType;

    public static List<RowFragmentDto> ReadFragments(byte[] page)
    {
        uint slotCount =
            BinaryPrimitives.ReadUInt32LittleEndian(page.AsSpan(SdfFormat.SlotCountFieldOffset))
            & SdfFormat.SlotCountFieldMask;

        if (slotCount > SdfFormat.SlotArrayBaseIndex + 1)
        {
            throw new InvalidDataException("The slot count exceeds the page directory.");
        }

        List<RowFragmentDto> fragments = [];

        for (int slotIndex = 0; slotIndex < slotCount; slotIndex++)
        {
            int slotOffset = SdfFormat.SlotEntryLength * (SdfFormat.SlotArrayBaseIndex - slotIndex);
            byte flags = page[slotOffset + SdfFormat.SlotEntryFlagsOffset];

            if ((flags & SdfFormat.SlotFlagGhost) != 0)
            {
                continue;
            }

            uint slotValue = BinaryPrimitives.ReadUInt32LittleEndian(
                page.AsSpan(slotOffset + SdfFormat.SlotEntryDwordOffset)
            );
            int recordOffset = (int)(slotValue & SdfFormat.RecordOffsetMask);
            int lengthField = (int)((slotValue >> SdfFormat.RecordLengthFieldShift) & SdfFormat.RecordLengthFieldMask);

            if (lengthField <= SdfFormat.RecordLengthFieldBias)
            {
                continue;
            }

            int recordLength = lengthField - SdfFormat.RecordLengthFieldBias;
            int start = recordOffset + SdfFormat.RowHeaderLength;

            if (
                start > SdfFormat.PageSize
                || recordLength > SdfFormat.PageSize - start
                || recordOffset + SdfFormat.RowContinuationOffset + SdfFormat.SlotEntryLength > SdfFormat.PageSize
            )
            {
                continue;
            }

            uint continuation = BinaryPrimitives.ReadUInt32LittleEndian(
                page.AsSpan(recordOffset + SdfFormat.RowContinuationOffset)
            );

            fragments.Add(
                new RowFragmentDto
                {
                    Bytes = page.AsSpan(start, recordLength).ToArray(),
                    ContinuationLogicalPageId = continuation >> SdfFormat.ContinuationLogicalPageIdShift,
                    ContinuationSlotIndex = (int)(continuation & SdfFormat.ContinuationSlotIndexMask),
                    HasContinuation = continuation != 0,
                    IsFirstFragment = (flags & SdfFormat.SlotFlagFirstFragment) != 0,
                    SlotIndex = slotIndex,
                }
            );
        }

        return fragments;
    }
}
