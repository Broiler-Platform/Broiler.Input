// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   6
// Annotated:        6/6
// Exempt:           3
// Human-reviewed:   0/6
// IP risk:          Low
// Security risk:    High
// Criteria:         3/3
// Resource impact:  0/10 max
// Unverified:       6
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Buffers.Binary;
using System.Collections.Generic;

namespace Broiler.Input.Linux;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=F30385
// Hairs-Falsified-If: TryRead64 or ReadAll64 reads out of bounds, misaligns 64-bit input_event field offsets (0/8/16/18/20), or fails to advance bytesConsumed by InputEvent64Size (24).
// Hairs-Human:        PENDING
public static class LinuxInputEventParser
{
    public const int InputEvent64Size = 24;
    public const long TimestampFrequency = 1_000_000;
    public const string TimestampClockName = "Linux evdev";

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=07DD73
    // Hairs-Falsified-If: Length check allows fewer than 24 bytes, field slice offsets or endianness diverge from 64-bit Linux struct input_event, or timestamp arithmetic overflows.
    // Hairs-Human:        PENDING
    public static bool TryRead64(ReadOnlySpan<byte> bytes, out LinuxInputEvent inputEvent, out int bytesConsumed)
    {
        inputEvent = default;
        bytesConsumed = 0;

        if (bytes.Length < InputEvent64Size)
            return false;

        long seconds = ReadInt64(bytes[..8]);
        long microseconds = ReadInt64(bytes.Slice(8, 8));
        ushort type = ReadUInt16(bytes.Slice(16, 2));
        ushort code = ReadUInt16(bytes.Slice(18, 2));
        int value = ReadInt32(bytes.Slice(20, 4));

        inputEvent = new LinuxInputEvent(new InputTimestamp((seconds * TimestampFrequency) + microseconds, TimestampFrequency,
            TimestampClockName), type, code, value);

        bytesConsumed = InputEvent64Size;
        return true;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=64AE4F
    // Hairs-Falsified-If: Loop fails to advance consumed by eventSize on every iteration, causing an infinite loop or out-of-range span slice.
    // Hairs-Human:        PENDING
    public static int ReadAll64(ReadOnlySpan<byte> bytes, ICollection<LinuxInputEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);

        int consumed = 0;
        while (TryRead64(bytes[consumed..], out LinuxInputEvent inputEvent, out int eventSize))
        {
            events.Add(inputEvent);
            consumed += eventSize;
        }

        return consumed;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B4BDF2
    // Hairs-Human:        PENDING
    private static long ReadInt64(ReadOnlySpan<byte> value) => BitConverter.IsLittleEndian
            ? BinaryPrimitives.ReadInt64LittleEndian(value)
            : BinaryPrimitives.ReadInt64BigEndian(value);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=83DB4C
    // Hairs-Human:        PENDING
    private static int ReadInt32(ReadOnlySpan<byte> value) => BitConverter.IsLittleEndian
            ? BinaryPrimitives.ReadInt32LittleEndian(value)
            : BinaryPrimitives.ReadInt32BigEndian(value);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=877F84
    // Hairs-Human:        PENDING
    private static ushort ReadUInt16(ReadOnlySpan<byte> value) => BitConverter.IsLittleEndian
            ? BinaryPrimitives.ReadUInt16LittleEndian(value)
            : BinaryPrimitives.ReadUInt16BigEndian(value);
}
