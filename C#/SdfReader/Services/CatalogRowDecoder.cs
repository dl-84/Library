using System;
using System.Buffers.Binary;
using System.Text;
using SdfReader.Constants;
using SdfReader.Dtos;
using SdfReader.Enums;

namespace SdfReader.Services;

internal static class CatalogRowDecoder
{
    public static CatalogRowDto? Decode(byte[] row)
    {
        if (row.Length < CatalogSchema.RowHeaderLength + CatalogSchema.PresenceLength)
        {
            return null;
        }

        ReadOnlySpan<byte> presence = row.AsSpan(CatalogSchema.RowHeaderLength, CatalogSchema.PresenceLength);

        if (IsNull(presence, CatalogSchema.ObjectTypeColumnId))
        {
            return null;
        }

        int offset = CatalogSchema.RowHeaderLength + CatalogSchema.PresenceLength + CatalogSchema.BitRegionLength;

        if (offset + sizeof(ushort) > row.Length)
        {
            return null;
        }

        ushort objectType = BinaryPrimitives.ReadUInt16LittleEndian(row.AsSpan(offset));
        byte applicableTableId = GetApplicableTableId(objectType);
        CatalogRowDto result = new() { Kind = GetKind(applicableTableId) };

        foreach (CatalogFieldDto field in CatalogSchema.FixedFields)
        {
            if (field.TableId != CatalogSchema.CommonTableId && field.TableId != applicableTableId)
            {
                offset += field.Size;
                continue;
            }

            if (offset + field.Size > row.Length)
            {
                return null;
            }

            if (!IsNull(presence, field.ColumnId))
            {
                Assign(result, field, row.AsSpan(offset, field.Size));
            }

            offset += field.Size;
        }

        return ReadNames(result, row, presence) ? result : null;
    }

    private static void Assign(CatalogRowDto row, CatalogFieldDto field, ReadOnlySpan<byte> value)
    {
        switch (field.ColumnId)
        {
            case CatalogSchema.ColumnPositionColumnId:
                row.ColumnPosition = BinaryPrimitives.ReadUInt16LittleEndian(value);
                break;
            case CatalogSchema.ColumnPrecisionColumnId:
                row.ColumnPrecision = value[0];
                break;
            case CatalogSchema.ColumnScaleColumnId:
                row.ColumnScale = value[0];
                break;
            case CatalogSchema.ColumnSizeColumnId:
                row.ColumnSize = BinaryPrimitives.ReadUInt16LittleEndian(value);
                break;
            case CatalogSchema.ColumnTypeColumnId:
                row.ColumnType = BinaryPrimitives.ReadUInt16LittleEndian(value);
                break;
            case CatalogSchema.ObjectOrdinalColumnId:
                row.ObjectOrdinal = BinaryPrimitives.ReadUInt16LittleEndian(value);
                break;
            case CatalogSchema.TablePageIdColumnId:
                row.TablePageId = BinaryPrimitives.ReadUInt32LittleEndian(value);
                break;
        }
    }

    private static byte GetApplicableTableId(ushort objectType) =>
        objectType switch
        {
            CatalogSchema.ColumnTableId => CatalogSchema.ColumnTableId,
            CatalogSchema.ConstraintTableId => CatalogSchema.ConstraintTableId,
            CatalogSchema.IndexTableId => CatalogSchema.IndexTableId,
            CatalogSchema.TableTableId => CatalogSchema.TableTableId,
            _ => 0,
        };

    private static CatalogRowType GetKind(byte tableId) =>
        tableId switch
        {
            CatalogSchema.ColumnTableId => CatalogRowType.Column,
            CatalogSchema.ConstraintTableId => CatalogRowType.Constraint,
            CatalogSchema.IndexTableId => CatalogRowType.Index,
            CatalogSchema.TableTableId => CatalogRowType.Table,
            _ => CatalogRowType.Unknown,
        };

    private static bool IsNull(ReadOnlySpan<byte> presence, int columnId)
    {
        int byteIndex = columnId / 8;

        return byteIndex >= presence.Length || ((presence[byteIndex] >> (columnId % 8)) & SdfFormat.SingleBitMask) != 0;
    }

    private static string ReadName(ReadOnlySpan<byte> variableData, int start, int end)
    {
        ReadOnlySpan<byte> chunk = variableData[start..end];
        int terminator = chunk.IndexOf((byte)0);

        return Encoding.Latin1.GetString(terminator < 0 ? chunk : chunk[..terminator]);
    }

    private static bool ReadNames(CatalogRowDto result, byte[] row, ReadOnlySpan<byte> presence)
    {
        int directoryLength = SdfFormat.VariableDirectoryEntryLength * CatalogSchema.VariableColumnCount;

        if (CatalogSchema.FixedRegionEnd + directoryLength > row.Length)
        {
            return false;
        }

        ReadOnlySpan<byte> directory = row.AsSpan(CatalogSchema.FixedRegionEnd, directoryLength);
        ReadOnlySpan<byte> variableData = row.AsSpan(CatalogSchema.FixedRegionEnd + directoryLength);
        int ownerEnd = ReadDirectoryEnd(directory, 1);
        int nameEnd = ReadDirectoryEnd(directory, 2);

        if (!IsNull(presence, CatalogSchema.ObjectOwnerColumnId) && ownerEnd <= variableData.Length)
        {
            result.Owner = ReadName(variableData, 0, ownerEnd);
        }

        if (
            !IsNull(presence, CatalogSchema.ObjectNameColumnId)
            && ownerEnd <= nameEnd
            && nameEnd <= variableData.Length
        )
        {
            result.Name = ReadName(variableData, ownerEnd, nameEnd);
        }

        return true;
    }

    private static int ReadDirectoryEnd(ReadOnlySpan<byte> directory, int entryIndex) =>
        BinaryPrimitives.ReadUInt16LittleEndian(directory[(entryIndex * SdfFormat.VariableDirectoryEntryLength)..])
        & SdfFormat.VariableDirectoryOffsetMask;
}
