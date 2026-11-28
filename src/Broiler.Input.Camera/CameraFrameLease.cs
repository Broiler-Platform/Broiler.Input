// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           9
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    High
// Criteria:         3/3
// Resource impact:  1/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Linq;

namespace Broiler.Input.Camera;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=8; CL=3; Fingerprint=837E30
// Hairs-Falsified-If: _buffer can be observed as non-null or accessed after Dispose() due to unsynchronized read/write, or _planes retains no bounds validation against _buffer.Length.
// Hairs-Human:        PENDING
public sealed class CameraFrameLease(byte[] buffer, CameraFormat format, IEnumerable<CameraFramePlane> planes,
    InputTimestamp timestamp, long frameNumber, CameraFrameFlags flags = CameraFrameFlags.None,
    CameraRotation rotation = CameraRotation.None, CameraColorSpace colorSpace = CameraColorSpace.Unknown) : IDisposable
{
    private readonly CameraFramePlane[] _planes = planes?.ToArray() ?? throw new ArgumentNullException(nameof(planes));
    private byte[]? _buffer = buffer ?? throw new ArgumentNullException(nameof(buffer));

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=8; CL=3; Fingerprint=ACF79B
    // Hairs-Falsified-If: Concurrent Dispose() nulling _buffer races with the null-coalescing check and returns a ReadOnlyMemory<byte> after disposal or throws inconsistently.
    // Hairs-Human:        PENDING
    public ReadOnlyMemory<byte> Memory => _buffer ?? throw new ObjectDisposedException(nameof(CameraFrameLease));

    public CameraFormat Format { get; } = format ?? throw new ArgumentNullException(nameof(format));

    public IReadOnlyList<CameraFramePlane> Planes => _planes;

    public InputTimestamp Timestamp { get; } = timestamp;

    public long FrameNumber { get; } = frameNumber;

    public CameraFrameFlags Flags { get; } = flags;

    public CameraRotation Rotation { get; } = rotation;

    public CameraColorSpace ColorSpace { get; } = colorSpace;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=8; CL=3; Fingerprint=C24AF7
    // Hairs-Human:        PENDING
    public bool IsDisposed => _buffer is null;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=8; CL=3; Fingerprint=94DA5E
    // Hairs-Falsified-If: Non-volatile, unsynchronized assignment _buffer = null allows stale non-null reads from Memory/IsDisposed on other threads after Dispose() returns.
    // Hairs-Human:        PENDING
    public void Dispose() => _buffer = null;
}
