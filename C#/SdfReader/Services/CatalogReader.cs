using System;
using System.Collections.Generic;
using System.Linq;
using SdfReader.Constants;
using SdfReader.Dtos;
using SdfReader.Enums;
using SdfReader.Types;

namespace SdfReader.Services;

internal static class CatalogReader
{
    public static List<SdfTable> ReadTables(DatabaseContextDto context)
    {
        Dictionary<string, CatalogTable> tables = [];
        List<KeyValuePair<string, SdfColumn>> columns = [];

        foreach (CatalogRowDto? row in CollectRows(context).Select(CatalogRowDecoder.Decode))
        {
            if (row is { Kind: CatalogRowType.Table, Name: { } tableName, TablePageId: { } rootPage })
            {
                tables.TryAdd(tableName, new CatalogTable { Name = tableName, RootLogicalPageId = rootPage });
            }
            else if (
                row is
                {
                    Kind: CatalogRowType.Column,
                    Name: { } columnName,
                    Owner: { } owner,
                    ObjectOrdinal: { } ordinal,
                    ColumnType: { } type,
                    ColumnSize: { } size,
                }
            )
            {
                columns.Add(
                    new KeyValuePair<string, SdfColumn>(
                        owner,
                        new SdfColumn
                        {
                            DeclaredSize = size,
                            Name = columnName,
                            Ordinal = ordinal,
                            Position = row.ColumnPosition ?? ordinal,
                            Precision = row.ColumnPrecision ?? 0,
                            Scale = row.ColumnScale ?? 0,
                            Type = Enum.IsDefined((SdfColumnType)type) ? (SdfColumnType)type : SdfColumnType.Unknown,
                        }
                    )
                );
            }
        }

        foreach (KeyValuePair<string, SdfColumn> column in columns)
        {
            if (tables.TryGetValue(column.Key, out CatalogTable? table))
            {
                table.Columns.Add(column.Value);
            }
        }

        return
        [
            .. tables
                .Values.OrderBy(table => table.Name, StringComparer.Ordinal)
                .Select(table => new SdfTable(
                    table.Name,
                    [.. table.Columns.OrderBy(column => column.Ordinal)],
                    SpaceMapReader.ReadHeapPages(context.Storage, context.Resolver, table.RootLogicalPageId),
                    context
                )),
        ];
    }

    private static List<byte[]> CollectRows(DatabaseContextDto context)
    {
        PageStorage storage = context.Storage;
        List<int> catalogPages = SpaceMapReader.ReadHeapPages(
            storage,
            context.Resolver,
            SdfFormat.CatalogRootLogicalPageId
        );
        HashSet<int> catalogPageSet = [.. catalogPages];
        HashSet<(int Page, int SlotIndex)> continuationTargets = [];

        foreach (
            RowFragmentDto fragment in catalogPages.SelectMany(pageNumber =>
                PageReader.ReadFragments(storage.ReadPage(pageNumber))
            )
        )
        {
            if (ResolveContinuation(fragment, context, catalogPageSet) is { } target)
            {
                continuationTargets.Add((target, fragment.ContinuationSlotIndex));
            }
        }

        List<byte[]> rows = [];

        foreach (int pageNumber in catalogPages)
        {
            foreach (RowFragmentDto fragment in PageReader.ReadFragments(storage.ReadPage(pageNumber)))
            {
                if (fragment.IsFirstFragment && !continuationTargets.Contains((pageNumber, fragment.SlotIndex)))
                {
                    rows.Add(
                        RowChain.Assemble(storage, fragment, continuation =>
                            ResolveContinuation(continuation, context, catalogPageSet)
                        )
                    );
                }
            }
        }

        return rows;
    }

    private static int? ResolveContinuation(
        RowFragmentDto fragment,
        DatabaseContextDto context,
        HashSet<int> catalogPageSet
    )
    {
        if (!fragment.HasContinuation || !context.Resolver.TryResolve(fragment.ContinuationLogicalPageId, out int page))
        {
            return null;
        }

        return catalogPageSet.Contains(page) ? page : null;
    }

    private class CatalogTable
    {
        public List<SdfColumn> Columns { get; } = [];

        public required string Name { get; init; }

        public required uint RootLogicalPageId { get; init; }
    }
}
