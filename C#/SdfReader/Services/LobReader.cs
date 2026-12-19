using System;
using System.Collections.Generic;
using System.IO;
using SdfReader.Constants;

namespace SdfReader.Services;

internal class LobReader(PageStorage storage, LogicalPageResolver resolver)
{
    private const int PayloadLength = SdfFormat.PageSize - SdfFormat.LobPageHeaderLength;

    public byte[] Read(ReadOnlySpan<byte> inlineTail, long totalLength)
    {
        if (totalLength <= SdfFormat.LobInlineThreshold)
        {
            return inlineTail.Length < totalLength
                ? throw new InvalidDataException("An inline value is shorter than its declared length.")
                : inlineTail[..(int)totalLength].ToArray();
        }

        long pagesNeeded = (totalLength + PayloadLength - 1) / PayloadLength;

        if (pagesNeeded > storage.PageCount)
        {
            throw new InvalidDataException("A value is longer than the database.");
        }

        List<int> pages = ResolvePages(inlineTail, totalLength, (int)pagesNeeded);

        if (pages.Count != pagesNeeded)
        {
            throw new InvalidDataException("A long value could not be resolved completely.");
        }

        byte[] result = new byte[totalLength];

        for (int index = 0; index < pages.Count; index++)
        {
            byte[] page = storage.ReadPage(pages[index]);
            int resultOffset = index * PayloadLength;
            int take = (int)Math.Min(PayloadLength, totalLength - resultOffset);

            page.AsSpan(SdfFormat.LobPageHeaderLength, take).CopyTo(result.AsSpan(resultOffset));
        }

        return result;
    }

    private List<int> ResolvePages(ReadOnlySpan<byte> inlineTail, long totalLength, int pagesNeeded)
    {
        List<uint> logicalPageIds = [];

        if (totalLength <= SdfFormat.LobSingleLevelThreshold)
        {
            logicalPageIds = PackedSlots.ReadUntilNull(inlineTail, 0, Math.Min(pagesNeeded, SdfFormat.LobSlotsPerPage));
        }
        else
        {
            List<uint> mapPageIds = PackedSlots.ReadUntilNull(inlineTail, 0, 1);

            if (mapPageIds.Count > 0 && resolver.TryResolve(mapPageIds[0], out int mapPage))
            {
                byte[] map = storage.ReadPage(mapPage);

                if (map[SdfFormat.PageTypeOffset] == SdfFormat.LobMapPageType)
                {
                    logicalPageIds = PackedSlots.ReadUntilNull(
                        map,
                        SdfFormat.LobPageHeaderLength,
                        Math.Min(pagesNeeded, SdfFormat.LobSlotsPerMapPage)
                    );
                }
            }
        }

        List<int> pages = [];

        foreach (uint logicalPageId in logicalPageIds)
        {
            if (!resolver.TryResolve(logicalPageId, out int page))
            {
                break;
            }

            pages.Add(page);
        }

        return pages;
    }
}
