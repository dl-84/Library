using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using SdfReader.Constants;

namespace SdfReader.Services;

internal static class PackedSlots
{
    public static uint Read(ReadOnlySpan<byte> bytes, int baseOffset, int slotIndex)
    {
        int wordOffset = baseOffset + (slotIndex / SdfFormat.PackedSlotsPerWord * SdfFormat.PackedWordBytes);

        if (wordOffset + SdfFormat.PackedWordBytes > bytes.Length)
        {
            return 0;
        }

        int bitOffset = SdfFormat.PackedSlotBits * (slotIndex % SdfFormat.PackedSlotsPerWord);
        ulong word = BinaryPrimitives.ReadUInt64LittleEndian(bytes[wordOffset..]);

        return (uint)((word >> bitOffset) & SdfFormat.PackedSlotMask);
    }

    public static List<uint> ReadUntilNull(ReadOnlySpan<byte> bytes, int baseOffset, int maximumSlots)
    {
        List<uint> slots = [];

        for (int slotIndex = 0; slotIndex < maximumSlots; slotIndex++)
        {
            int wordOffset = baseOffset + (slotIndex / SdfFormat.PackedSlotsPerWord * SdfFormat.PackedWordBytes);

            if (wordOffset + SdfFormat.PackedWordBytes > bytes.Length)
            {
                break;
            }

            uint value = Read(bytes, baseOffset, slotIndex);

            if (value == SdfFormat.PackedNullSlot)
            {
                break;
            }

            slots.Add(value);
        }

        return slots;
    }
}
