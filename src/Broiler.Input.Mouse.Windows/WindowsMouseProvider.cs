// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   11
// Annotated:        11/11
// Exempt:           4
// Human-reviewed:   0/11
// IP risk:          Low
// Security risk:    High
// Criteria:         5/5
// Resource impact:  3/10 max
// Unverified:       11
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.Native.Windows;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Broiler.Input.Windows;

namespace Broiler.Input.Mouse.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=810A08
// Hairs-Falsified-If: BeginMouseLeaveTracking passes an invalid HWND or mismatched TRACKMOUSEEVENT size to TrackMouseEvent, or OpenAsync/OpenDefaultAsync leaks a newly created WindowsMouseInputDevice if opening fails.
// Hairs-Human:        PENDING
public sealed class WindowsMouseProvider(IInputClock? clock = null) : IMouseInputProvider, IInputDeviceWatcher, IWindowsInputMessageSink
{
    private const int RawInputDeviceArrival = 1;
    private const int RawInputDeviceRemoval = 2;

    private const uint TmeLeave = 0x00000002;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=4FEC3C
    // Hairs-Human:        PENDING
    private static readonly InputDeviceDescriptor s_descriptor = new(InputDeviceId.FromOpaqueValue("windows:mouse:semantic-message-source"),
        InputKind.Mouse, "Windows mouse message source", InputDeviceAvailability.Available,
        [
            new InputCapability("delivery", "semantic-window-messages"),
            new InputCapability("raw-input-registration", "explicit-lease"),
            new InputCapability("buttons", "left,right,middle,x1,x2"),
            new InputCapability("wheel", "vertical,horizontal"),
            new InputCapability("hot-plug", "WM_INPUT_DEVICE_CHANGE"),
        ]);

    private readonly IInputClock _clock = clock ?? WindowsInputClock.Shared;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=4910EE
    // Hairs-Human:        PENDING
    public event Action<InputDeviceChange>? DeviceChanged;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=2742FB
    // Hairs-Human:        PENDING
    public bool ProcessMessage(in WindowsInputMessage message)
    {
        if (message.Message != WindowsMessageIds.InputDeviceChange)
            return false;

        DeviceChanged?.Invoke(new InputDeviceChange(
            ChangeKindFromWParam(message.WParam),
            s_descriptor,
            message.Timestamp));
        return false;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=8A1D22
    // Hairs-Human:        PENDING
    public ValueTask<IReadOnlyList<InputDeviceDescriptor>> GetDevicesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult<IReadOnlyList<InputDeviceDescriptor>>([s_descriptor]);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=E0CB93
    // Hairs-Falsified-If: If device.OpenAsync throws after CreateDevice constructs the WindowsMouseInputDevice, the created device is not disposed before propagating the exception.
    // Hairs-Human:        PENDING
    public async ValueTask<MouseInputDevice> OpenAsync(InputDeviceDescriptor descriptor,MouseOpenOptions options,
        CancellationToken cancellationToken = default)
    {
        WindowsMouseInputDevice device = CreateDevice(descriptor, options);
        await device.OpenAsync(cancellationToken).ConfigureAwait(false);
        return device;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=A86E49
    // Hairs-Falsified-If: If device.OpenAsync throws after CreateDevice constructs the default WindowsMouseInputDevice, the created device is not disposed before propagating the exception.
    // Hairs-Human:        PENDING
    public async ValueTask<WindowsMouseInputDevice> OpenDefaultAsync(MouseOpenOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        WindowsMouseInputDevice device = CreateDevice(s_descriptor, options ?? new MouseOpenOptions());
        await device.OpenAsync(cancellationToken).ConfigureAwait(false);
        return device;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=74A91F
    // Hairs-Falsified-If: targetWindow is passed directly to coordinator.RegisterMouse without checking for IntPtr.Zero, or the returned WindowsRawInputRegistrationLease is leaked if not disposed by the caller.
    // Hairs-Human:        PENDING
    public static WindowsRawInputRegistrationLease RegisterRawInput(IntPtr targetWindow,
        WindowsRawInputRegistrationCoordinator coordinator,WindowsRawInputRegistrationOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(coordinator);
        return coordinator.RegisterMouse(targetWindow, options);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=20EB53
    // Hairs-Falsified-If: WindowNative.TRACKMOUSEEVENT layout or CbSize from Marshal.SizeOf mismatches Win32 TrackMouseEvent expectations, or targetWindow is an invalid HWND causing TrackMouseEvent to fail.
    // Hairs-Human:        PENDING
    public static void BeginMouseLeaveTracking(IntPtr targetWindow)
    {
        if (targetWindow == IntPtr.Zero)
            throw new ArgumentException("Mouse leave tracking requires a target window.", nameof(targetWindow));

        var tracking = new WindowNative.TRACKMOUSEEVENT
        {
            CbSize = (uint)Marshal.SizeOf<WindowNative.TRACKMOUSEEVENT>(),
            DwFlags = TmeLeave,
            HwndTrack = targetWindow,
            DwHoverTime = 0,
        };

        if (!WindowNative.TrackMouseEvent(ref tracking))
            throw new Win32Exception(Marshal.GetLastWin32Error(), "TrackMouseEvent failed.");
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=B63A1F
    // Hairs-Human:        PENDING
    private WindowsMouseInputDevice CreateDevice(InputDeviceDescriptor descriptor, MouseOpenOptions options)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        ArgumentNullException.ThrowIfNull(options);

        if (descriptor.Id != s_descriptor.Id)
            throw new ArgumentException("The descriptor did not come from this provider.", nameof(descriptor));

        return new WindowsMouseInputDevice(descriptor, options, _clock);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=CFAEC8
    // Hairs-Human:        PENDING
    private static InputDeviceChangeKind ChangeKindFromWParam(IntPtr wParam) =>
        unchecked((int)(long)wParam) switch
        {
            RawInputDeviceArrival => InputDeviceChangeKind.Added,
            RawInputDeviceRemoval => InputDeviceChangeKind.Removed,
            _ => InputDeviceChangeKind.Changed,
        };
}
