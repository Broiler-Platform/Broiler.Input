// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   5
// Annotated:        5/5
// Exempt:           5
// Human-reviewed:   0/5
// IP risk:          Low
// Security risk:    High
// Criteria:         5/5
// Resource impact:  4/10 max
// Unverified:       5
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.InteropServices;
using Broiler.Native.Linux.Input;
using Microsoft.Win32.SafeHandles;

namespace Broiler.Input.Linux;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=7149C8
// Hairs-Falsified-If: Concurrent Dispose and FileDescriptor access races on _disposed or DangerousGetHandle without AddRef, or Open leaks fd if SafeFileHandle construction throws.
// Hairs-Human:        PENDING
public sealed class LinuxEventDeviceStream : IDisposable
{
    private readonly SafeFileHandle _handle;
    private bool _disposed;

    private LinuxEventDeviceStream(string eventName, string eventPath, SafeFileHandle handle)
    {
        EventName = eventName;
        EventPath = eventPath;
        _handle = handle;
    }

    public string EventName { get; }

    public string EventPath { get; }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=E872A2
    // Hairs-Falsified-If: DangerousGetHandle returns an invalidated fd concurrently with Dispose because no reference counting (DangerousAddRef) or synchronization protects _handle.
    // Hairs-Human:        PENDING
    public int FileDescriptor
    {
        get
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return _handle.DangerousGetHandle().ToInt32();
        }
    }

    /// <summary>
    /// Reads the range/resolution of an absolute axis (EVIOCGABS). Used to
    /// normalize touchpad motion; returns false when the axis is unavailable.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=1C36E8
    // Hairs-Falsified-If: FileDescriptor is closed between the _disposed check and TryGetAbsInfo ioctl call, causing use of an invalid or recycled fd.
    // Hairs-Human:        PENDING
    public bool TryGetAbsoluteAxis(ushort absCode, out int minimum, out int maximum, out int resolution)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        return LinuxNativeMethods.TryGetAbsInfo(FileDescriptor, absCode, out minimum, out maximum, out resolution);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=259637
    // Hairs-Falsified-If: An exception between LinuxNativeMethods.Open returning fd >= 0 and SafeFileHandle ownership assignment leaks the raw file descriptor.
    // Hairs-Human:        PENDING
    public static LinuxEventDeviceStream Open(string eventPath, string? eventName = null)
    {
        if (!OperatingSystem.IsLinux())
            throw new PlatformNotSupportedException("Linux evdev event devices can only be opened on Linux.");

        ArgumentException.ThrowIfNullOrWhiteSpace(eventPath);
        string sanitizedName = string.IsNullOrWhiteSpace(eventName)
            ? System.IO.Path.GetFileName(eventPath)
            : eventName;

        int flags = LinuxNativeMethods.O_RDONLY | LinuxNativeMethods.O_CLOEXEC | LinuxNativeMethods.O_NONBLOCK;
        int fd = LinuxNativeMethods.Open(eventPath, flags);
        if (fd < 0)
            throw LinuxEvdevFaults.CreateException(Marshal.GetLastPInvokeError(), "open", sanitizedName);

        SafeFileHandle handle = new(new IntPtr(fd), ownsHandle: true);
        LinuxNativeMethods.TrySetMonotonicClock(fd);
        return new LinuxEventDeviceStream(sanitizedName, eventPath, handle);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=0EF926
    // Hairs-Falsified-If: Non-atomic _disposed check/assignment allows double-dispose races or premature handle closure while FileDescriptor callers are executing.
    // Hairs-Human:        PENDING
    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _handle.Dispose();
    }
}
