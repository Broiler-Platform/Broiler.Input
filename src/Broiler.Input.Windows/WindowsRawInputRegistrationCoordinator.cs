// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   8
// Annotated:        8/8
// Exempt:           2
// Human-reviewed:   0/8
// IP risk:          Low
// Security risk:    Critical
// Criteria:         5/5
// Resource impact:  4/10 max
// Unverified:       8
//
// GENERATED - DO NOT EDIT MANUALLY

using static Broiler.Native.Windows.Input.RawInputRegistrationNative;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;

namespace Broiler.Input.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=378958
// Hairs-Falsified-If: Concurrent Register/Release races or RAWINPUTDEVICE struct marshaling mismatch desynchronize _leases from OS Raw Input registration state.
// Hairs-Human:        PENDING
[SupportedOSPlatform("windows")]
public sealed class WindowsRawInputRegistrationCoordinator
{

    private readonly Lock _gate = new();
    private readonly Dictionary<RegistrationKey, WindowsRawInputRegistrationLease> _leases = [];

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=BCEE22
    // Hairs-Human:        PENDING
    public WindowsRawInputRegistrationLease RegisterKeyboard(IntPtr targetWindow, WindowsRawInputRegistrationOptions? options = null) =>
        Register(WindowsRawInputDeviceKind.Keyboard, GenericDesktopUsagePage, KeyboardUsage, targetWindow, options);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=8F4F0B
    // Hairs-Human:        PENDING
    public WindowsRawInputRegistrationLease RegisterMouse(IntPtr targetWindow, WindowsRawInputRegistrationOptions? options = null) =>
        Register(WindowsRawInputDeviceKind.Mouse, GenericDesktopUsagePage, MouseUsage, targetWindow, options);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=2C1716
    // Hairs-Falsified-If: Lock (_gate) fails to prevent concurrent duplicate OS Raw Input registration or leaks native registration if lease creation fails after RegisterNative succeeds.
    // Hairs-Human:        PENDING
    private WindowsRawInputRegistrationLease Register(WindowsRawInputDeviceKind kind, ushort usagePage,
        ushort usage, IntPtr targetWindow, WindowsRawInputRegistrationOptions? options)
    {
        WindowsRawInputRegistrationOptions effectiveOptions = options ?? new WindowsRawInputRegistrationOptions();
        effectiveOptions.Validate(targetWindow);

        RegistrationKey key = new(usagePage, usage);

        lock (_gate)
        {
            if (_leases.TryGetValue(key, out WindowsRawInputRegistrationLease? existing) && !existing.IsDisposed)
                throw new InvalidOperationException($"Raw Input {kind} is already registered for this process.");

            uint flags = 0;

            if (effectiveOptions.ReceiveInputWhenNotFocused)
                flags |= RidevInputSink;

            if (effectiveOptions.SuppressLegacyMessages)
                flags |= RidevNoLegacy;

            if (effectiveOptions.ObserveDeviceChanges)
                flags |= RidevDevNotify;

            RegisterNative(usagePage, usage, flags, targetWindow, "RegisterRawInputDevices failed.");

            WindowsRawInputRegistrationLease lease = new(this, kind, targetWindow, effectiveOptions);
            _leases[key] = lease;
            return lease;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=C60315
    // Hairs-Falsified-If: TryRegisterNative(RidevRemove) executes even when lease is no longer the active entry in _leases, or _leases removal races without lock (_gate).
    // Hairs-Human:        PENDING
    internal void Release(WindowsRawInputRegistrationLease lease)
    {
        RegistrationKey key = lease.Kind switch
        {
            WindowsRawInputDeviceKind.Mouse => new RegistrationKey(GenericDesktopUsagePage, MouseUsage),
            WindowsRawInputDeviceKind.Keyboard => new RegistrationKey(GenericDesktopUsagePage, KeyboardUsage),
            _ => throw new ArgumentOutOfRangeException(nameof(lease)),
        };

        lock (_gate)
        {
            if (_leases.TryGetValue(key, out WindowsRawInputRegistrationLease? registered) &&
                ReferenceEquals(registered, lease))
            {
                _leases.Remove(key);
            }

            if (!TryRegisterNative(key.UsagePage, key.Usage, RidevRemove, IntPtr.Zero, out int error))
                lease.SetLastUnregisterError(error);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=E08128
    // Hairs-Falsified-If: Win32 error code from TryRegisterNative is dropped or overwritten before constructing Win32Exception.
    // Hairs-Human:        PENDING
    private static void RegisterNative(ushort usagePage, ushort usage, uint flags, IntPtr targetWindow, string message)
    {
        if (!TryRegisterNative(usagePage, usage, flags, targetWindow, out int error))
            throw new Win32Exception(error, message);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=206E06
    // Hairs-Falsified-If: RawInputDevice layout or Marshal.SizeOf<RawInputDevice>() cbSize mismatches Win32 RAWINPUTDEVICE, or Marshal.GetLastWin32Error() is not captured immediately on RegisterRawInputDevices failure.
    // Hairs-Human:        PENDING
    private static bool TryRegisterNative(ushort usagePage, ushort usage, uint flags, IntPtr targetWindow, out int error)
    {
        RawInputDevice[] devices = [
            new RawInputDevice
            {
                UsagePage = usagePage,
                Usage = usage,
                Flags = flags,
                TargetWindow = targetWindow,
            }];

        bool registered = RegisterRawInputDevices(devices, (uint)devices.Length, (uint)Marshal.SizeOf<RawInputDevice>());
        error = registered ? 0 : Marshal.GetLastWin32Error();
        return registered;
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=E2E6EC
    // Hairs-Human:        PENDING
    private readonly record struct RegistrationKey(ushort UsagePage, ushort Usage);

}
