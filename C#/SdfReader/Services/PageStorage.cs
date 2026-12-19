using System;
using System.IO;
using SdfReader.Constants;

namespace SdfReader.Services;

internal sealed class PageStorage : IDisposable
{
    private readonly Stream _stream;

    public PageStorage(Stream stream)
    {
        _stream = stream;

        if (stream.Length == 0 || stream.Length % SdfFormat.PageSize != 0)
        {
            throw new InvalidDataException("File size is not a multiple of the page size.");
        }

        PageCount = (int)(stream.Length / SdfFormat.PageSize);
    }

    public int PageCount { get; }

    public void Dispose()
    {
        _stream.Dispose();
    }

    public byte[] ReadPage(int pageNumber)
    {
        if (pageNumber < 0 || pageNumber >= PageCount)
        {
            throw new InvalidDataException($"Page {pageNumber} is outside the file.");
        }

        byte[] page = new byte[SdfFormat.PageSize];

        _stream.Position = (long)pageNumber * SdfFormat.PageSize;
        _stream.ReadExactly(page);

        return page;
    }
}
