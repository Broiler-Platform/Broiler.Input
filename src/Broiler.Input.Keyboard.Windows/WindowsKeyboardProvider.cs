// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   10
// Annotated:        10/10
// Exempt:           3
// Human-reviewed:   0/10
// IP risk:          Low
// Security risk:    High
// Criteria:         4/4
// Resource impact:  3/10 max
// Unverified:       10
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Broiler.Input.Windows;

namespace Broiler.Input.Keyboard.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=A556D2
// Hairs-Falsified-If: OpenAsync/OpenDefaultAsync leaks WindowsKeyboardInputDevice on failure or RegisterRawInput passes an invalid HWND/coordinator.
// Hairs-Human:        PENDING
public sealed class WindowsKeyboardProvider(IInputClock? clock = null) : IKeyboardInputProvider, IInputDeviceWatcher, IWindowsInputMessageSink
{
    private const int RawInputDeviceArrival = 1;
    private const int RawInputDeviceRemoval = 2;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=3147D0
    // Hairs-Human:        PENDING
    private static readonly InputDeviceDescriptor s_descriptor = new(InputDeviceId.FromOpaqueValue("windows:keyboard:semantic-message-source"),
        InputKind.Keyboard, "Windows keyboard message source", InputDeviceAvailability.Available,
        [
            new InputCapability("delivery", "semantic-window-messages"),
            new InputCapability("raw-input-registration", "explicit-lease"),
            new InputCapability("text", "WM_CHAR"),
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

        DeviceChanged?.Invoke(new InputDeviceChange(ChangeKindFromWParam(message.WParam), s_descriptor, message.Timestamp));
        return false;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=8A1D22
    // Hairs-Human:        PENDING
    public ValueTask<IReadOnlyList<InputDeviceDescriptor>> GetDevicesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult<IReadOnlyList<InputDeviceDescriptor>>([s_descriptor]);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=6968D5
    // Hairs-Falsified-If: Created WindowsKeyboardInputDevice is leaked if device.OpenAsync throws or cancels before returning.
    // Hairs-Human:        PENDING
    public async ValueTask<KeyboardInputDevice> OpenAsync(InputDeviceDescriptor descriptor, KeyboardOpenOptions options,
        CancellationToken cancellationToken = default)
    {
        WindowsKeyboardInputDevice device = CreateDevice(descriptor, options);
        await device.OpenAsync(cancellationToken).ConfigureAwait(false);
        return device;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=06B0F3
    // Hairs-Falsified-If: Created WindowsKeyboardInputDevice is leaked if device.OpenAsync throws or cancels before returning.
    // Hairs-Human:        PENDING
    public async ValueTask<WindowsKeyboardInputDevice> OpenDefaultAsync(KeyboardOpenOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        WindowsKeyboardInputDevice device = CreateDevice(s_descriptor, options ?? new KeyboardOpenOptions());
        await device.OpenAsync(cancellationToken).ConfigureAwait(false);
        return device;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=8C1FFB
    // Hairs-Falsified-If: Unvalidated targetWindow HWND or unowned coordinator causes RegisterKeyboard to fail or leak the registration lease.
    // Hairs-Human:        PENDING
    public static WindowsRawInputRegistrationLease RegisterRawInput(IntPtr targetWindow,
        WindowsRawInputRegistrationCoordinator coordinator, WindowsRawInputRegistrationOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(coordinator);
        return coordinator.RegisterKeyboard(targetWindow, options);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; CS=7; CL=5; Fingerprint=52D431
    // Hairs-Human:        PENDING
    private WindowsKeyboardInputDevice CreateDevice(InputDeviceDescriptor descriptor, KeyboardOpenOptions options)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        ArgumentNullException.ThrowIfNull(options);

        if (descriptor.Id != s_descriptor.Id)
            throw new ArgumentException("The descriptor did not come from this provider.", nameof(descriptor));

        return new WindowsKeyboardInputDevice(descriptor, options, _clock);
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
