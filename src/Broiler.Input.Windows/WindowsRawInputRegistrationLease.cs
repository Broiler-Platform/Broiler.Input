// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           7
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    High
// Criteria:         3/3
// Resource impact:  3/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.Versioning;
using System.Threading;

namespace Broiler.Input.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=6B2A40
// Hairs-Falsified-If: Dispose() allows _owner.Release(this) to run more than once concurrently or IsDisposed reads stale _disposed state across threads.
// Hairs-Human:        PENDING
[SupportedOSPlatform("windows")]
public sealed class WindowsRawInputRegistrationLease : IDisposable
{
    private readonly WindowsRawInputRegistrationCoordinator _owner;
    private int _disposed;

    internal WindowsRawInputRegistrationLease(WindowsRawInputRegistrationCoordinator owner, WindowsRawInputDeviceKind kind,
        IntPtr targetWindow, WindowsRawInputRegistrationOptions options)
    {
        _owner = owner;
        Kind = kind;
        TargetWindow = targetWindow;
        Options = options;
    }

    public WindowsRawInputDeviceKind Kind { get; }

    public IntPtr TargetWindow { get; }

    public WindowsRawInputRegistrationOptions Options { get; }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B317AD
    // Hairs-Falsified-If: Reading _disposed without Volatile.Read returns stale disposal state across threads.
    // Hairs-Human:        PENDING
    public bool IsDisposed => Volatile.Read(ref _disposed) != 0;

    public int? LastUnregisterError { get; private set; }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=BF8F58
    // Hairs-Falsified-If: Non-atomic _disposed check-then-set allows _owner.Release(this) to execute multiple times under concurrent Dispose() calls.
    // Hairs-Human:        PENDING
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 0)
            _owner.Release(this);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=165E7D
    // Hairs-Human:        PENDING
    internal void SetLastUnregisterError(int error) => LastUnregisterError = error;
}
