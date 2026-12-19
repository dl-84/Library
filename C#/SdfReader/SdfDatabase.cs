using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SdfReader.Constants;
using SdfReader.Dtos;
using SdfReader.Enums;
using SdfReader.Services;
using SdfReader.Types;

namespace SdfReader;

public sealed class SdfDatabase : IDisposable
{
    private readonly DatabaseContextDto _context;

    private readonly Dictionary<string, SdfTable> _tablesByName;

    private SdfDatabase(DatabaseContextDto context, SdfFormatVersionType formatVersion, List<SdfTable> tables)
    {
        _context = context;
        FormatVersion = formatVersion;
        Tables = [.. tables.Select(table => table.Name)];
        _tablesByName = new Dictionary<string, SdfTable>(StringComparer.OrdinalIgnoreCase);

        foreach (SdfTable table in tables)
        {
            _tablesByName.TryAdd(table.Name, table);
        }
    }

    public SdfFormatVersionType FormatVersion { get; }

    public IReadOnlyList<string> Tables { get; }

    public static SdfOpenResult Open(string path)
    {
        if (!File.Exists(path))
        {
            return Fail(SdfErrorType.FileNotFound, $"File not found: {path}");
        }

        FileStream stream;

        try
        {
            stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return Fail(SdfErrorType.Unreadable, exception.Message);
        }

        return Open(stream);
    }

    public void Dispose()
    {
        _context.Storage.Dispose();
    }

    public SdfTable GetTable(string name)
    {
        return !_tablesByName.TryGetValue(name, out SdfTable? table)
            ? throw new ArgumentException($"No table named '{name}'.", nameof(name))
            : table;
    }

    private static SdfErrorDto Close(Stream stream, SdfErrorType kind, string message)
    {
        stream.Dispose();

        return Fail(kind, message);
    }

    private static SdfErrorDto Fail(SdfErrorType kind, string message) => new() { Kind = kind, Message = message };

    private static SdfOpenResult Open(Stream stream)
    {
        try
        {
            PageStorage storage;

            try
            {
                storage = new PageStorage(stream);
            }
            catch (InvalidDataException exception)
            {
                return Close(stream, SdfErrorType.NotSdfFile, exception.Message);
            }

            byte[] header = storage.ReadPage(0);
            uint rawVersion = BinaryPrimitives.ReadUInt32LittleEndian(header.AsSpan(SdfFormat.FormatVersionOffset));

            if (!Enum.IsDefined((SdfFormatVersionType)rawVersion))
            {
                return Close(stream, SdfErrorType.NotSdfFile, "The file is not a SQL Server Compact database.");
            }

            if (BinaryPrimitives.ReadUInt32LittleEndian(header.AsSpan(SdfFormat.EncryptionModeOffset)) != 0)
            {
                return Close(stream, SdfErrorType.Encrypted, "Encrypted databases are not supported.");
            }

            DatabaseContextDto context = new(storage);

            if (!context.Resolver.TryResolve(SdfFormat.CatalogRootLogicalPageId, out _))
            {
                return Close(stream, SdfErrorType.NotSdfFile, "The file has no system catalog.");
            }

            return new SdfDatabase(context, (SdfFormatVersionType)rawVersion, CatalogReader.ReadTables(context));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return Close(stream, SdfErrorType.Unreadable, exception.Message);
        }
        catch (Exception exception)
            when (exception
                    is InvalidDataException
                        or ArgumentException
                        or IndexOutOfRangeException
                        or OverflowException
            )
        {
            return Close(stream, SdfErrorType.Corrupt, exception.Message);
        }
    }
}
