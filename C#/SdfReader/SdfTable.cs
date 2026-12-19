using System;
using System.Collections.Generic;
using SdfReader.Dtos;
using SdfReader.Services;
using SdfReader.Types;

namespace SdfReader;

public class SdfTable
{
    private readonly IReadOnlyDictionary<string, int> _columnIndexes;

    private readonly DatabaseContextDto _context;

    private readonly IReadOnlyList<int> _dataPages;

    private readonly RowDecoder _decoder;

    internal SdfTable(
        string name,
        IReadOnlyList<SdfColumn> columns,
        IReadOnlyList<int> dataPages,
        DatabaseContextDto context
    )
    {
        Name = name;
        Columns = columns;
        _dataPages = dataPages;
        _context = context;
        _decoder = new RowDecoder(columns, context.Lobs);

        Dictionary<string, int> columnIndexes = new(StringComparer.OrdinalIgnoreCase);

        for (int index = 0; index < columns.Count; index++)
        {
            columnIndexes.TryAdd(columns[index].Name, index);
        }

        _columnIndexes = columnIndexes;
    }

    public IReadOnlyList<SdfColumn> Columns { get; }

    public string Name { get; }

    public IEnumerable<SdfRow> ReadRows()
    {
        foreach (int pageNumber in _dataPages)
        {
            byte[] page = _context.Storage.ReadPage(pageNumber);
            byte ownerObjectId = PageReader.GetOwnerObjectId(page);

            foreach (RowFragmentDto fragment in PageReader.ReadFragments(page))
            {
                if (fragment.IsFirstFragment)
                {
                    byte[] bytes = RowChain.Assemble(_context.Storage, fragment, continuation =>
                        ResolveContinuation(continuation, ownerObjectId)
                    );

                    yield return new SdfRow(_columnIndexes, _decoder.Decode(bytes));
                }
            }
        }
    }

    private int? ResolveContinuation(RowFragmentDto fragment, byte ownerObjectId)
    {
        if (
            !fragment.HasContinuation
            || !_context.Resolver.TryResolve(fragment.ContinuationLogicalPageId, out int target)
        )
        {
            return null;
        }

        byte[] targetPage = _context.Storage.ReadPage(target);

        return PageReader.IsDataPage(targetPage) && PageReader.GetOwnerObjectId(targetPage) == ownerObjectId
            ? target
            : null;
    }
}
