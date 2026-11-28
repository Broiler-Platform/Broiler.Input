// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   7
// Annotated:        7/7
// Exempt:           3
// Human-reviewed:   0/7
// IP risk:          Low
// Security risk:    High
// Criteria:         4/4
// Resource impact:  4/10 max
// Unverified:       7
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Broiler.Input.Linux;

namespace Broiler.Input.Keyboard.Linux;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=F540E9
// Hairs-Falsified-If: LinuxEvdevDeviceCache or LinuxKeyboardInputDevice returned by OpenAsync leaks device handles or bypasses _options.ValidateRawAccess().
// Hairs-Human:        PENDING
public sealed class LinuxKeyboardProvider(LinuxEvdevProviderOptions? options = null, IInputClock? clock = null)
    : IKeyboardInputProvider, IInputDeviceWatcher
{
    private readonly LinuxEvdevProviderOptions _options = (options ?? new LinuxEvdevProviderOptions()).Normalize();
    private readonly IInputClock _clock = clock ?? StopwatchInputClock.Shared;
    private readonly LinuxEvdevDeviceCache _cache = new(LinuxEvdevDeviceKind.Keyboard, (options ?? new LinuxEvdevProviderOptions()).Normalize());

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=4910EE
    // Hairs-Human:        PENDING
    public event Action<InputDeviceChange>? DeviceChanged;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=FCB624
    // Hairs-Human:        PENDING
    public static LinuxInputDependencyReport CheckDependencies(string inputDirectory =
        LinuxEventDeviceAccessProbe.DefaultInputDirectory) => LinuxInputDependencies.CheckBaseline(inputDirectory);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=3BDA97
    // Hairs-Falsified-If: _cache.Discover() throws unhandled I/O exceptions, ignores cancellationToken, or returns non-keyboard descriptors.
    // Hairs-Human:        PENDING
    public ValueTask<IReadOnlyList<InputDeviceDescriptor>> GetDevicesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<LinuxEvdevDeviceInfo> devices = _cache.Discover();

        return ValueTask.FromResult<IReadOnlyList<InputDeviceDescriptor>>([.. devices.Select(static device => device.Descriptor)]);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=D1C24B
    // Hairs-Falsified-If: _cache.Refresh dispatches DeviceChanged with stale descriptors or skips cancellationToken checks.
    // Hairs-Human:        PENDING
    public ValueTask RefreshDevicesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _cache.Refresh(_clock, change => DeviceChanged?.Invoke(change));
        return ValueTask.CompletedTask;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; CS=7; CL=5; Fingerprint=EA5205
    // Hairs-Falsified-If: Constructed LinuxKeyboardInputDevice leaks if keyboard.OpenAsync fails or non-keyboard/permission-denied descriptors are accepted.
    // Hairs-Human:        PENDING
    public async ValueTask<KeyboardInputDevice> OpenAsync(InputDeviceDescriptor descriptor, 
        KeyboardOpenOptions options, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        ArgumentNullException.ThrowIfNull(options);
        
        cancellationToken.ThrowIfCancellationRequested();

        _options.ValidateRawAccess();
        
        if (descriptor.Kind != InputKind.Keyboard)
            throw new ArgumentException("Linux keyboard providers only open keyboard descriptors.", nameof(descriptor));

        LinuxEvdevDeviceInfo device = ResolveDevice(descriptor);
        
        if (device.Descriptor.Availability == InputDeviceAvailability.PermissionDenied)
            throw new LinuxInputException(new InputFault(InputErrorCategory.PermissionDenied, "Linux keyboard event device permission denied. Check input group membership, udev rules, container device pass-through, or seat-broker policy.", null, null, "evdev"));

        LinuxKeyboardInputDevice keyboard = new(device.Descriptor, device.EventPath, device.EventName, _options.PollTimeoutMilliseconds, _clock);
        await keyboard.OpenAsync(cancellationToken).ConfigureAwait(false);
        
        return keyboard;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=98F98C
    // Hairs-Human:        PENDING
    private LinuxEvdevDeviceInfo ResolveDevice(InputDeviceDescriptor descriptor) =>
        _cache.Resolve(descriptor.Id) ?? throw new LinuxInputException(new InputFault(InputErrorCategory.DeviceNotFound,
            "Linux keyboard event device was not found.", null, null, "evdev"));
}
