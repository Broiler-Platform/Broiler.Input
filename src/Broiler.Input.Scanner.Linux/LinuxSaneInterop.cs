// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   32
// Annotated:        32/32
// Exempt:           35
// Human-reviewed:   0/32
// IP risk:          Low
// Security risk:    Critical
// Criteria:         13/13
// Resource impact:  3/10 max
// Unverified:       32
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using NativeSane = Broiler.Native.Linux.Scanner;

namespace Broiler.Input.Scanner.Linux;

internal enum SaneStatus
{
    Good = 0,
    Unsupported = 1,
    Cancelled = 2,
    DeviceBusy = 3,
    Inval = 4,
    Eof = 5,
    Jammed = 6,
    NoDocs = 7,
    CoverOpen = 8,
    IoError = 9,
    NoMem = 10,
    AccessDenied = 11,
}

internal enum SaneFrame
{
    Gray = 0,
    Rgb = 1,
    Red = 2,
    Green = 3,
    Blue = 4,
}

internal enum SaneValueType
{
    Bool = 0,
    Int = 1,
    Fixed = 2,
    String = 3,
    Button = 4,
    Group = 5,
}

internal enum SaneUnit
{
    None = 0,
    Pixel = 1,
    Bit = 2,
    Mm = 3,
    Dpi = 4,
    Percent = 5,
    Microsecond = 6,
}

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=8B98D6
// Hairs-Human:        PENDING
internal sealed record SaneDeviceInfo(
    string Name,
    string Vendor,
    string Model,
    string Type);

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=C98AAF
// Hairs-Human:        PENDING
internal readonly record struct SaneParameters(
    SaneFrame Format,
    bool LastFrame,
    int BytesPerLine,
    int PixelsPerLine,
    int Lines,
    int Depth);

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=CD9045
// Hairs-Human:        PENDING
internal interface ILinuxSaneInterop
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=7528A1
    // Hairs-Human:        PENDING
    SaneStatus Init(out int versionCode);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=34994E
    // Hairs-Human:        PENDING
    void Exit();

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=2A753E
    // Hairs-Human:        PENDING
    SaneStatus GetDevices(bool localOnly, out IReadOnlyList<SaneDeviceInfo> devices);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=1AA5EF
    // Hairs-Human:        PENDING
    SaneStatus Open(string deviceName, out IntPtr handle);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=66FC95
    // Hairs-Human:        PENDING
    void Close(IntPtr handle);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=10E359
    // Hairs-Human:        PENDING
    bool TrySetStringOption(IntPtr handle, string optionName, string value);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=350AD6
    // Hairs-Human:        PENDING
    bool TrySetIntOrFixedOption(IntPtr handle, string optionName, double value);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=0FFB42
    // Hairs-Human:        PENDING
    SaneStatus GetParameters(IntPtr handle, out SaneParameters parameters);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=9B2F3F
    // Hairs-Human:        PENDING
    SaneStatus Start(IntPtr handle);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=8F1D44
    // Hairs-Human:        PENDING
    SaneStatus Read(IntPtr handle, Span<byte> buffer, out int bytesRead);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=CA184F
    // Hairs-Human:        PENDING
    void Cancel(IntPtr handle);
}

// Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=CF590E
// Hairs-Falsified-If: NativeSane.LinuxSaneNative interop calls, unsafe pointer pinning, or Marshal pointer/struct/UTF-8 operations mismatch sane/sane.h ABI, dereference invalid pointers, or leak CoTaskMem/SANE handles
// Hairs-Human:        PENDING
internal sealed class NativeLinuxSaneInterop : ILinuxSaneInterop
{
    public static NativeLinuxSaneInterop Shared { get; } = new();

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=0BDF03
    // Hairs-Falsified-If: NativeSane.LinuxSaneNative.Init fails to initialize libsane state or misses non-DllNotFoundException native load failures
    // Hairs-Human:        PENDING
    public SaneStatus Init(out int versionCode)
    {
        try
        {
            return (SaneStatus)NativeSane.LinuxSaneNative.Init(out versionCode, IntPtr.Zero);
        }
        catch (DllNotFoundException)
        {
            versionCode = 0;
            return SaneStatus.Unsupported;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=5C9352
    // Hairs-Falsified-If: NativeSane.LinuxSaneNative.Exit is called when libsane is still in use by active handles or throws unexpected native exceptions
    // Hairs-Human:        PENDING
    public void Exit()
    {
        try
        {
            NativeSane.LinuxSaneNative.Exit();
        }
        catch (DllNotFoundException)
        {
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; Fingerprint=E2106C
    // Hairs-Falsified-If: sane_get_devices returns a non-NULL-terminated device_list array or invalid SANE_Device pointers causing out-of-bounds Marshal.ReadIntPtr or PtrToStructure reads
    // Hairs-Human:        PENDING
    public SaneStatus GetDevices(bool localOnly, out IReadOnlyList<SaneDeviceInfo> devices)
    {
        devices = [];
        try
        {
            SaneStatus status = (SaneStatus)NativeSane.LinuxSaneNative.GetDevices(out IntPtr deviceList, localOnly ? 1 : 0);
            if (status != SaneStatus.Good || deviceList == IntPtr.Zero)
                return status;

            List<SaneDeviceInfo> list = [];
            for (int index = 0; ; index++)
            {
                IntPtr entryPtr = Marshal.ReadIntPtr(deviceList, index * IntPtr.Size);
                if (entryPtr == IntPtr.Zero)
                    break;

                NativeSane.SaneDevice native = Marshal.PtrToStructure<NativeSane.SaneDevice>(entryPtr);
                string? name = Marshal.PtrToStringUTF8(native.Name);
                if (string.IsNullOrWhiteSpace(name))
                    continue;

                string vendor = Marshal.PtrToStringUTF8(native.Vendor) ?? string.Empty;
                string model = Marshal.PtrToStringUTF8(native.Model) ?? string.Empty;
                string type = Marshal.PtrToStringUTF8(native.Type) ?? string.Empty;
                list.Add(new SaneDeviceInfo(name, vendor, model, type));
            }

            devices = list;
            return SaneStatus.Good;
        }
        catch (DllNotFoundException)
        {
            return SaneStatus.Unsupported;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=011B12
    // Hairs-Falsified-If: Opened handle returned by NativeSane.LinuxSaneNative.Open is not paired with Close(handle) or fails to zero handle on error
    // Hairs-Human:        PENDING
    public SaneStatus Open(string deviceName, out IntPtr handle)
    {
        try
        {
            return (SaneStatus)NativeSane.LinuxSaneNative.Open(deviceName, out handle);
        }
        catch (DllNotFoundException)
        {
            handle = IntPtr.Zero;
            return SaneStatus.Unsupported;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=CD8AFD
    // Hairs-Falsified-If: Close is invoked with a dangling or double-freed non-zero SANE handle or throws DllNotFoundException if libsane is absent
    // Hairs-Human:        PENDING
    public void Close(IntPtr handle)
    {
        if (handle != IntPtr.Zero)
            NativeSane.LinuxSaneNative.Close(handle);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=6B45FF
    // Hairs-Falsified-If: CoTaskMemUTF8 buffer allocated for value is smaller than descriptor.Size when sane_control_option writes back into value, or utf8 is not freed on exception
    // Hairs-Human:        PENDING
    public bool TrySetStringOption(IntPtr handle, string optionName, string value)
    {
        if (!TryFindOption(handle, optionName, out int index, out NativeSane.SaneOptionDescriptor descriptor) ||
            descriptor.Type != NativeSane.SaneValueType.String)
        {
            return false;
        }

        IntPtr utf8 = Marshal.StringToCoTaskMemUTF8(value);
        try
        {
            return NativeSane.LinuxSaneNative.ControlOption(handle, index, NativeSane.SaneAction.SetValue, utf8, out _) == NativeSane.SaneStatus.Good;
        }
        finally
        {
            Marshal.FreeCoTaskMem(utf8);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=EFC6B3
    // Hairs-Falsified-If: descriptor.Size is greater than sizeof(int) so ControlOption reads or writes past stack variable rawValue, or fixed-point scaling overflows int
    // Hairs-Human:        PENDING
    public unsafe bool TrySetIntOrFixedOption(IntPtr handle, string optionName, double value)
    {
        if (!TryFindOption(handle, optionName, out int index, out NativeSane.SaneOptionDescriptor descriptor))
            return false;

        int rawValue = descriptor.Type switch
        {
            NativeSane.SaneValueType.Int => (int)Math.Round(value),
            NativeSane.SaneValueType.Fixed => (int)Math.Round(value * (1 << NativeSane.LinuxSaneNative.SANE_FIXED_SCALE_SHIFT)),
            _ => 0,
        };

        if (descriptor.Type is not (NativeSane.SaneValueType.Int or NativeSane.SaneValueType.Fixed))
            return false;

        return NativeSane.LinuxSaneNative.ControlOption(handle, index, NativeSane.SaneAction.SetValue, (IntPtr)(&rawValue), out _) == NativeSane.SaneStatus.Good;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=F0C4AA
    // Hairs-Falsified-If: NativeSane.SaneParameters layout or enum values diverge from SANE_Parameters in sane/sane.h or output is used when status != Good
    // Hairs-Human:        PENDING
    public SaneStatus GetParameters(IntPtr handle, out SaneParameters parameters)
    {
        SaneStatus status = (SaneStatus)NativeSane.LinuxSaneNative.GetParameters(handle, out NativeSane.SaneParameters native);
        parameters = new SaneParameters(
            (SaneFrame)native.Format,
            native.LastFrame != 0,
            native.BytesPerLine,
            native.PixelsPerLine,
            native.Lines,
            native.Depth);
        return status;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=8AA05D
    // Hairs-Falsified-If: Start is invoked with an invalid or closed handle or fails to propagate SANE status errors before Read
    // Hairs-Human:        PENDING
    public SaneStatus Start(IntPtr handle) => (SaneStatus)NativeSane.LinuxSaneNative.Start(handle);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=9341E5
    // Hairs-Falsified-If: sane_read writes more than buffer.Length bytes at pinned ptr or sets bytesRead outside 0..buffer.Length
    // Hairs-Human:        PENDING
    public unsafe SaneStatus Read(IntPtr handle, Span<byte> buffer, out int bytesRead)
    {
        fixed (byte* ptr = buffer)
        {
            return (SaneStatus)NativeSane.LinuxSaneNative.Read(handle, (IntPtr)ptr, buffer.Length, out bytesRead);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=40252B
    // Hairs-Falsified-If: Cancel is called on an invalid or closed handle or violates libsane thread-safety requirements for sane_cancel
    // Hairs-Human:        PENDING
    public void Cancel(IntPtr handle)
    {
        if (handle != IntPtr.Zero)
            NativeSane.LinuxSaneNative.Cancel(handle);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=94B560
    // Hairs-Falsified-If: Option 0 size is not sizeof(int) when reading count, GetOptionDescriptor returns an invalid pointer, or SaneOptionDescriptor layout mismatches SANE_Option_Descriptor
    // Hairs-Human:        PENDING
    private static unsafe bool TryFindOption(IntPtr handle, string optionName, out int optionIndex, out NativeSane.SaneOptionDescriptor descriptor)
    {
        optionIndex = -1;
        descriptor = default;

        int count = 0;
        if (NativeSane.LinuxSaneNative.ControlOption(handle, 0, NativeSane.SaneAction.GetValue, (IntPtr)(&count), out _) != NativeSane.SaneStatus.Good || count <= 0)
            return false;

        for (int i = 1; i < count; i++)
        {
            IntPtr descPtr = NativeSane.LinuxSaneNative.GetOptionDescriptor(handle, i);
            if (descPtr == IntPtr.Zero)
                continue;

            NativeSane.SaneOptionDescriptor candidate = Marshal.PtrToStructure<NativeSane.SaneOptionDescriptor>(descPtr);
            string? name = Marshal.PtrToStringUTF8(candidate.Name);
            if (string.Equals(name, optionName, StringComparison.OrdinalIgnoreCase))
            {
                optionIndex = i;
                descriptor = candidate;
                return true;
            }
        }

        return false;
    }
}

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A16F83
// Hairs-Human:        PENDING
internal static class LinuxScannerFaults
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=7B4CF2
    // Hairs-Human:        PENDING
    public static InputScannerException CreateException(SaneStatus status, string message)
    {
        (InputFault fault, ScannerFaultCode faultCode) = CreateFault(status, message);
        return new InputScannerException(fault, faultCode);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=DE4836
    // Hairs-Human:        PENDING
    public static (InputFault Fault, ScannerFaultCode FaultCode) CreateFault(SaneStatus status, string message)
    {
        (InputErrorCategory category, ScannerFaultCode faultCode) = status switch
        {
            SaneStatus.AccessDenied => (InputErrorCategory.PermissionDenied, ScannerFaultCode.None),
            SaneStatus.DeviceBusy => (InputErrorCategory.DeviceBusy, ScannerFaultCode.None),
            SaneStatus.Unsupported or SaneStatus.Inval => (InputErrorCategory.UnsupportedCapability, ScannerFaultCode.None),
            SaneStatus.Cancelled => (InputErrorCategory.CaptureDiscontinuity, ScannerFaultCode.TransferAborted),
            SaneStatus.Jammed => (InputErrorCategory.CaptureDiscontinuity, ScannerFaultCode.PaperJam),
            SaneStatus.NoDocs => (InputErrorCategory.CaptureDiscontinuity, ScannerFaultCode.FeederEmpty),
            SaneStatus.CoverOpen => (InputErrorCategory.CaptureDiscontinuity, ScannerFaultCode.CoverOpen),
            SaneStatus.IoError => (InputErrorCategory.DeviceRemoved, ScannerFaultCode.None),
            _ => (InputErrorCategory.NativeFailure, ScannerFaultCode.None),
        };

        string fullMessage = $"{message} Native error: SANE status {(int)status} ({GetStatusName(status)}).";
        InputFault fault = new(category, fullMessage, nativeErrorCode: (int)status, nativeFacility: "SANE");
        return (fault, faultCode);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=539E7A
    // Hairs-Human:        PENDING
    public static void ThrowIfFailed(SaneStatus status, string message)
    {
        if (status != SaneStatus.Good)
            throw CreateException(status, message);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=CF0A3B
    // Hairs-Human:        PENDING
    private static string GetStatusName(SaneStatus status) => status switch
    {
        SaneStatus.Good => "SANE_STATUS_GOOD",
        SaneStatus.Unsupported => "SANE_STATUS_UNSUPPORTED",
        SaneStatus.Cancelled => "SANE_STATUS_CANCELLED",
        SaneStatus.DeviceBusy => "SANE_STATUS_DEVICE_BUSY",
        SaneStatus.Inval => "SANE_STATUS_INVAL",
        SaneStatus.Eof => "SANE_STATUS_EOF",
        SaneStatus.Jammed => "SANE_STATUS_JAMMED",
        SaneStatus.NoDocs => "SANE_STATUS_NO_DOCS",
        SaneStatus.CoverOpen => "SANE_STATUS_COVER_OPEN",
        SaneStatus.IoError => "SANE_STATUS_IO_ERROR",
        SaneStatus.NoMem => "SANE_STATUS_NO_MEM",
        SaneStatus.AccessDenied => "SANE_STATUS_ACCESS_DENIED",
        _ => "SANE_STATUS_UNKNOWN",
    };
}
