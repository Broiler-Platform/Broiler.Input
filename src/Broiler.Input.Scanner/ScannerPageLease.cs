// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   5
// Annotated:        5/5
// Exempt:           11
// Human-reviewed:   0/5
// IP risk:          Low
// Security risk:    High
// Criteria:         3/3
// Resource impact:  2/10 max
// Unverified:       5
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Linq;

namespace Broiler.Input.Scanner;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=8; CL=3; Fingerprint=BA317E
// Hairs-Falsified-If: Memory returns a ReadOnlyMemory<byte> backed by _buffer after Dispose() sets _buffer to null, or Dispose() fails to prevent post-disposal buffer access.
// Hairs-Human:        PENDING
public sealed class ScannerPageLease : IDisposable
{
    private readonly ScannerImagePlane[] _planes;
    private byte[]? _buffer;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=8; CL=3; Fingerprint=CB13F6
    // Hairs-Human:        PENDING
    public ScannerPageLease(byte[] buffer, int width, int height, ScannerFormat format,
        IEnumerable<ScannerImagePlane> planes, InputTimestamp timestamp, long pageNumber,
        ScannerPageFlags flags = ScannerPageFlags.None, ScannerRotation rotation = ScannerRotation.None,
        ScannerColorSpace colorSpace = ScannerColorSpace.Unknown)
    {
        _buffer = buffer ?? throw new ArgumentNullException(nameof(buffer));

        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), "Scanned page width must be positive.");

        if (height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height), "Scanned page height must be positive.");

        if (pageNumber < 0)
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Scanned page number must not be negative.");

        Width = width;
        Height = height;
        Format = format ?? throw new ArgumentNullException(nameof(format));
        _planes = planes?.ToArray() ?? throw new ArgumentNullException(nameof(planes));
        Timestamp = timestamp;
        PageNumber = pageNumber;
        Flags = flags;
        Rotation = rotation;
        ColorSpace = colorSpace;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=8; CL=3; Fingerprint=73FC8A
    // Hairs-Falsified-If: Memory returns a slice over a null _buffer instead of throwing ObjectDisposedException after Dispose(), or exposes a writable array reference.
    // Hairs-Human:        PENDING
    public ReadOnlyMemory<byte> Memory => _buffer ?? throw new ObjectDisposedException(nameof(ScannerPageLease));

    public int Width { get; }

    public int Height { get; }

    public ScannerFormat Format { get; }

    public IReadOnlyList<ScannerImagePlane> Planes => _planes;

    public InputTimestamp Timestamp { get; }

    public long PageNumber { get; }

    public ScannerPageFlags Flags { get; }

    public ScannerRotation Rotation { get; }

    public ScannerColorSpace ColorSpace { get; }

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=8; CL=3; Fingerprint=C24AF7
    // Hairs-Human:        PENDING
    public bool IsDisposed => _buffer is null;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=8; CL=3; Fingerprint=94DA5E
    // Hairs-Falsified-If: Dispose() retains the reference to _buffer or throws when invoked multiple times.
    // Hairs-Human:        PENDING
    public void Dispose() => _buffer = null;
}
