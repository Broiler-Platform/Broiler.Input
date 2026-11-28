// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   5
// Annotated:        5/5
// Exempt:           7
// Human-reviewed:   0/5
// IP risk:          Low
// Security risk:    High
// Criteria:         3/3
// Resource impact:  1/10 max
// Unverified:       5
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Microphone;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=8; CL=3; Fingerprint=AB7A07
// Hairs-Falsified-If: Concurrent access to Memory and Dispose() races on _buffer without synchronization, or caller mutates the passed byte[] while Memory is exposed.
// Hairs-Human:        PENDING
public sealed class MicrophoneBufferLease : IDisposable
{
    private byte[]? _buffer;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=8; CL=3; Fingerprint=A14D64
    // Hairs-Human:        PENDING
    public MicrophoneBufferLease(byte[] buffer, MicrophoneFormat format, InputTimestamp timestamp, 
        long devicePosition, MicrophoneBufferFlags flags)
    {
        _buffer = buffer ?? throw new ArgumentNullException(nameof(buffer));
        Format = format ?? throw new ArgumentNullException(nameof(format));
        Timestamp = timestamp;
        DevicePosition = devicePosition;
        Flags = flags;

        int bytesPerFrame = format.BytesPerFrame;
        FrameCount = bytesPerFrame == 0 ? 0 : buffer.Length / bytesPerFrame;
        Duration = format.SampleRate <= 0
            ? TimeSpan.Zero
            : TimeSpan.FromSeconds((double)FrameCount / format.SampleRate);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=8; CL=3; Fingerprint=B745AB
    // Hairs-Falsified-If: Reading Memory concurrently with Dispose() races on _buffer and can return a ReadOnlyMemory<byte> backed by a disposed buffer or throw unexpectedly.
    // Hairs-Human:        PENDING
    public ReadOnlyMemory<byte> Memory => _buffer ?? throw new ObjectDisposedException(nameof(MicrophoneBufferLease));

    public MicrophoneFormat Format { get; }

    public InputTimestamp Timestamp { get; }

    public long DevicePosition { get; }

    public int FrameCount { get; }

    public TimeSpan Duration { get; }

    public MicrophoneBufferFlags Flags { get; }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=8; CL=3; Fingerprint=C24AF7
    // Hairs-Human:        PENDING
    public bool IsDisposed => _buffer is null;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=8; CL=3; Fingerprint=94DA5E
    // Hairs-Falsified-If: Dispose() clears _buffer without Volatile or lock synchronization, allowing concurrent Memory reads to observe a stale buffer reference.
    // Hairs-Human:        PENDING
    public void Dispose() => _buffer = null;
}
