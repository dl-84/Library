namespace SdfReader.Constants;

internal static class SdfFormat
{
    public const int BitmapBitsOffset = 32;

    public const int BitmapFirstSetOffset = 18;

    public const int BitmapLastSetOffset = 20;

    public const byte BitmapPageType = 0x80;

    public const int CatalogRootLogicalPageId = 1027;

    public const int ContinuationLogicalPageIdShift = 12;

    public const uint ContinuationSlotIndexMask = 0xFFF;

    public const byte DataPageType = 0x40;

    public const int EncryptionModeOffset = 184;

    public const int FormatVersionOffset = 16;

    public const int HeaderMapAPageOffset = 44;

    public const int LobInlineThreshold = 0xF8;

    public const byte LobMapPageType = 0x90;

    public const int LobPageHeaderLength = 16;

    public const int LobSingleLevelThreshold = 0x5CA30;

    public const int LobSlotsPerMapPage = 1527;

    public const int LobSlotsPerPage = 93;

    public const int LobValueHeaderLength = 8;

    public const uint LogicalPageIdMask = 0xFFFFF;

    public const int LogicalPageIdOffset = 4;

    public const int MapAPageDataOffset = 16;

    public const uint MapAPageLogicalId = 1;

    public const byte MapAPageType = 0x10;

    public const int MapBPageDataOffset = 16;

    public const uint MapBPageLogicalId = 2;

    public const byte MapBPageType = 0x20;

    public const uint MapBRangeFirstLogicalId = 1027;

    public const uint MapBRangeLogicalIdSpan = 1527;

    public const int MaxRowContinuationHops = 64;

    public const int OwnerObjectIdOffset = 16;

    public const uint PackedNullSlot = 0xFFFFF;

    public const int PackedSlotBits = 20;

    public const ulong PackedSlotMask = 0xFFFFF;

    public const int PackedSlotsPerWord = 3;

    public const int PackedWordBytes = 8;

    public const int PageSize = 4096;

    public const byte PageTypeMask = 0xF0;

    public const int PageTypeOffset = 6;

    public const int RecordLengthFieldBias = 4;

    public const uint RecordLengthFieldMask = 0xFFF;

    public const int RecordLengthFieldShift = 12;

    public const uint RecordOffsetMask = 0xFFF;

    public const int RowContinuationOffset = 24;

    public const int RowHeaderLength = 28;

    public const int RowInternalHeaderLength = 4;

    public const int SingleBitMask = 1;

    public const int SlotArrayBaseIndex = 1017;

    public const uint SlotCountFieldMask = 0xFFF;

    public const int SlotCountFieldOffset = 20;

    public const int SlotEntryDwordOffset = 24;

    public const int SlotEntryFlagsOffset = 27;

    public const int SlotEntryLength = 4;

    public const byte SlotFlagFirstFragment = 0x02;

    public const byte SlotFlagGhost = 0x01;

    public const int SpaceMapBaseOffset = 16;

    public const int SpaceMapCountOffset = 0;

    public const int SpaceMapIndirectFlagOffset = 4;

    public const int SpaceMapIndirectGroupCount = 32;

    public const uint SpaceMapIndirectGroupSpan = 32512;

    public const int SpaceMapSlotsOffset = 8;

    public const int SpaceMapStride = 96;

    public const byte TableRootPageType = 0x30;

    public const ushort VariableDirectoryCompressedFlag = 0x8000;

    public const int VariableDirectoryEntryLength = 2;

    public const ushort VariableDirectoryOffsetMask = 0x7FFF;
}
