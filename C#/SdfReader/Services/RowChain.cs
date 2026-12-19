using System;
using System.Collections.Generic;
using System.IO;
using SdfReader.Constants;
using SdfReader.Dtos;

namespace SdfReader.Services;

internal static class RowChain
{
    public static byte[] Assemble(PageStorage storage, RowFragmentDto first, Func<RowFragmentDto, int?> resolveTarget)
    {
        List<byte> assembled = [.. first.Bytes];
        int? nextPage = resolveTarget(first);
        int nextSlotIndex = first.ContinuationSlotIndex;
        int hops = 0;

        while (nextPage is { } page && hops < SdfFormat.MaxRowContinuationHops)
        {
            hops++;

            RowFragmentDto? next = PageReader
                .ReadFragments(storage.ReadPage(page))
                .Find(fragment => fragment.SlotIndex == nextSlotIndex);

            if (next is null)
            {
                throw new InvalidDataException("A row continuation chain could not be resolved.");
            }

            assembled.AddRange(next.Bytes);
            nextSlotIndex = next.ContinuationSlotIndex;
            nextPage = resolveTarget(next);
        }

        return nextPage is not null
            ? throw new InvalidDataException("A row continuation chain is too long.")
            : [.. assembled];
    }
}
