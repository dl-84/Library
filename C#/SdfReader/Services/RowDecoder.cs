using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SdfReader.Constants;
using SdfReader.Enums;
using SdfReader.Types;

namespace SdfReader.Services;

internal class RowDecoder
{
    private const decimal MoneyScale = 10000m;

    private const int NumericMagnitudeLength = 16;

    private const int NumericMagnitudeOffset = 3;

    private const int NumericMaximumScale = 28;

    private const int NumericPositiveSign = 1;

    private const int NumericUsableMagnitudeLength = 12;

    private static readonly DateTime DateEpoch = new(1900, 1, 1);

    private readonly int[] _bitColumns;

    private readonly SdfColumn[] _columns;

    private readonly int[] _fixedColumns;

    private readonly LobReader _lobReader;

    private readonly int[] _variableColumns;

    public RowDecoder(IReadOnlyList<SdfColumn> columns, LobReader lobReader)
    {
        _columns = [.. columns];
        _lobReader = lobReader;
        _bitColumns = IndexesOf(column => column.IsBit);
        _fixedColumns = IndexesOf(column => !column.IsBit && !column.IsVariableLength);
        _variableColumns = IndexesOf(column => column.IsVariableLength);
    }

    public object?[] Decode(byte[] row)
    {
        object?[] values = new object?[_columns.Length];
        int presenceLength = (_columns.Length + 7) / 8;
        int bitRegionLength = (_bitColumns.Length + 7) / 8;
        int offset = SdfFormat.RowInternalHeaderLength;
        ReadOnlySpan<byte> presence = offset + presenceLength <= row.Length ? row.AsSpan(offset, presenceLength) : [];

        offset += presenceLength;

        ReadOnlySpan<byte> bitRegion =
            offset + bitRegionLength <= row.Length ? row.AsSpan(offset, bitRegionLength) : [];

        offset += bitRegionLength;

        foreach (int index in _fixedColumns)
        {
            SdfColumn column = _columns[index];
            int size = column.FixedSize;

            if (!IsNull(presence, column.Ordinal) && offset + size <= row.Length)
            {
                values[index] = DecodeFixed(column, row.AsSpan(offset, size));
            }

            offset += size;
        }

        for (int bitIndex = 0; bitIndex < _bitColumns.Length; bitIndex++)
        {
            int index = _bitColumns[bitIndex];

            if (!IsNull(presence, _columns[index].Ordinal) && bitIndex / 8 < bitRegion.Length)
            {
                values[index] = ((bitRegion[bitIndex / 8] >> (bitIndex % 8)) & SdfFormat.SingleBitMask) != 0;
            }
        }

        DecodeVariable(row, offset, presence, values);

        return values;
    }

    private static DateTime DecodeDateTime(ReadOnlySpan<byte> chunk)
    {
        uint ticks = BinaryPrimitives.ReadUInt32LittleEndian(chunk);
        int days = BinaryPrimitives.ReadInt32LittleEndian(chunk[sizeof(uint)..]);
        long milliseconds = (((long)ticks * 10) + 1) / 3;

        return DateEpoch.AddDays(days).AddTicks(milliseconds * TimeSpan.TicksPerMillisecond);
    }

    private static object DecodeFixed(SdfColumn column, ReadOnlySpan<byte> chunk) =>
        column.Type switch
        {
            SdfColumnType.BigInt => BinaryPrimitives.ReadInt64LittleEndian(chunk),
            SdfColumnType.DateTime => DecodeDateTime(chunk),
            SdfColumnType.Float => BinaryPrimitives.ReadDoubleLittleEndian(chunk),
            SdfColumnType.Int => BinaryPrimitives.ReadInt32LittleEndian(chunk),
            SdfColumnType.Money => BinaryPrimitives.ReadInt64LittleEndian(chunk) / MoneyScale,
            SdfColumnType.NChar => DecodeText(chunk, false),
            SdfColumnType.Numeric => DecodeNumeric(chunk),
            SdfColumnType.Real => BinaryPrimitives.ReadSingleLittleEndian(chunk),
            SdfColumnType.SmallInt => BinaryPrimitives.ReadInt16LittleEndian(chunk),
            SdfColumnType.TinyInt => chunk[0],
            SdfColumnType.UniqueIdentifier => new Guid(chunk[..16]),
            _ => chunk.ToArray(),
        };

    private static decimal DecodeNumeric(ReadOnlySpan<byte> chunk)
    {
        byte scale = chunk[1];
        bool isPositive = chunk[2] == NumericPositiveSign;
        ReadOnlySpan<byte> magnitude = chunk.Slice(NumericMagnitudeOffset, NumericMagnitudeLength);

        if (scale > NumericMaximumScale || magnitude[NumericUsableMagnitudeLength..].ContainsAnyExcept((byte)0))
        {
            throw new InvalidDataException("A numeric value does not fit into a decimal.");
        }

        return new decimal(
            BinaryPrimitives.ReadInt32LittleEndian(magnitude),
            BinaryPrimitives.ReadInt32LittleEndian(magnitude[sizeof(int)..]),
            BinaryPrimitives.ReadInt32LittleEndian(magnitude[(2 * sizeof(int))..]),
            !isPositive,
            scale
        );
    }

    private static string DecodeText(ReadOnlySpan<byte> chunk, bool isCompressed) =>
        isCompressed ? Encoding.Latin1.GetString(chunk) : Encoding.Unicode.GetString(chunk);

    private static bool IsNull(ReadOnlySpan<byte> presence, int ordinal)
    {
        int byteIndex = ordinal / 8;

        return byteIndex < presence.Length && ((presence[byteIndex] >> (ordinal % 8)) & SdfFormat.SingleBitMask) != 0;
    }

    private static ushort ReadDirectoryEntry(ReadOnlySpan<byte> directory, int position) =>
        BinaryPrimitives.ReadUInt16LittleEndian(directory[(position * SdfFormat.VariableDirectoryEntryLength)..]);

    private object DecodeLob(SdfColumn column, ReadOnlySpan<byte> chunk, bool isCompressed)
    {
        byte[] bytes = [];

        if (chunk.Length >= SdfFormat.LobValueHeaderLength)
        {
            uint length = BinaryPrimitives.ReadUInt32LittleEndian(chunk);

            bytes = _lobReader.Read(chunk[SdfFormat.LobValueHeaderLength..], length);
        }

        return column.Type == SdfColumnType.NText ? DecodeText(bytes, isCompressed) : bytes;
    }

    private void DecodeVariable(byte[] row, int offset, ReadOnlySpan<byte> presence, object?[] values)
    {
        bool allNull = true;

        foreach (int index in _variableColumns)
        {
            allNull &= IsNull(presence, _columns[index].Ordinal);
        }

        if (allNull)
        {
            return;
        }

        int directoryLength = SdfFormat.VariableDirectoryEntryLength * _variableColumns.Length;

        if (offset + directoryLength > row.Length)
        {
            return;
        }

        ReadOnlySpan<byte> directory = row.AsSpan(offset, directoryLength);
        ReadOnlySpan<byte> data = row.AsSpan(offset + directoryLength);

        for (int position = 0; position < _variableColumns.Length; position++)
        {
            int index = _variableColumns[position];
            SdfColumn column = _columns[index];

            if (IsNull(presence, column.Ordinal))
            {
                continue;
            }

            ushort entry = ReadDirectoryEntry(directory, position);
            int start = entry & SdfFormat.VariableDirectoryOffsetMask;
            int end =
                position + 1 < _variableColumns.Length
                    ? ReadDirectoryEntry(directory, position + 1) & SdfFormat.VariableDirectoryOffsetMask
                    : data.Length;

            if (start > end || end > data.Length)
            {
                continue;
            }

            bool isCompressed = (entry & SdfFormat.VariableDirectoryCompressedFlag) != 0;
            ReadOnlySpan<byte> chunk = data[start..end];

            values[index] = column.Type switch
            {
                SdfColumnType.Image or SdfColumnType.NText => DecodeLob(column, chunk, isCompressed),
                SdfColumnType.NVarChar => DecodeText(chunk, isCompressed),
                _ => chunk.ToArray(),
            };
        }
    }

    private int[] IndexesOf(Func<SdfColumn, bool> predicate) =>
        [
            .. Enumerable
                .Range(0, _columns.Length)
                .Where(index => predicate(_columns[index]))
                .OrderBy(index => _columns[index].Position),
        ];
}
