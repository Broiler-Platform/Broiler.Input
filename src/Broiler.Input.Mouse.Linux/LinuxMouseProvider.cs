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

namespace Broiler.Input.Mouse.Linux;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=C6063E
// Hairs-Falsified-If: _cache device enumeration/resolution races with RefreshDevicesAsync or OpenAsync fails to enforce access, kind, and permission checks before opening an OS device.
// Hairs-Human:        PENDING
public sealed class LinuxMouseProvider(LinuxEvdevProviderOptions? options = null, IInputClock? clock = null) :
    IMouseInputProvider, IInputDeviceWatcher
{
    private readonly LinuxEvdevProviderOptions _options = (options ?? new LinuxEvdevProviderOptions()).Normalize();
    private readonly IInputClock _clock = clock ?? StopwatchInputClock.Shared;
    private readonly LinuxEvdevDeviceCache _cache = new(LinuxEvdevDeviceKind.Mouse, (options ?? new LinuxEvdevProviderOptions()).Normalize());

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=4910EE
    // Hairs-Human:        PENDING
    public event Action<InputDeviceChange>? DeviceChanged;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=FCB624
    // Hairs-Human:        PENDING
    public static LinuxInputDependencyReport CheckDependencies(string inputDirectory = LinuxEventDeviceAccessProbe.DefaultInputDirectory) =>
        LinuxInputDependencies.CheckBaseline(inputDirectory);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=3BDA97
    // Hairs-Falsified-If: _cache.Discover() returns stale or invalid OS device descriptors or fails to honor cancellationToken before enumeration.
    // Hairs-Human:        PENDING
    public ValueTask<IReadOnlyList<InputDeviceDescriptor>> GetDevicesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<LinuxEvdevDeviceInfo> devices = _cache.Discover();

        return ValueTask.FromResult<IReadOnlyList<InputDeviceDescriptor>>([.. devices.Select(static device => device.Descriptor)]);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=7; CL=5; Fingerprint=D1C24B
    // Hairs-Falsified-If: _cache.Refresh mutates the device cache concurrently with Discover/Resolve or dispatches inconsistent DeviceChanged events.
    // Hairs-Human:        PENDING
    public ValueTask RefreshDevicesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _cache.Refresh(_clock, change => DeviceChanged?.Invoke(change));
        return ValueTask.CompletedTask;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; CS=7; CL=5; Fingerprint=767E4B
    // Hairs-Falsified-If: OpenAsync bypasses _options.ValidateRawAccess(), kind or permission checks, or leaks an opened LinuxMouseInputDevice if initialization fails.
    // Hairs-Human:        PENDING
    public async ValueTask<MouseInputDevice> OpenAsync(InputDeviceDescriptor descriptor, 
        MouseOpenOptions options, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        ArgumentNullException.ThrowIfNull(options);
        
        cancellationToken.ThrowIfCancellationRequested();

        _options.ValidateRawAccess();
        if (descriptor.Kind != InputKind.Mouse)
            throw new ArgumentException("Linux mouse providers only open mouse descriptors.", nameof(descriptor));

        LinuxEvdevDeviceInfo device = ResolveDevice(descriptor);
        if (device.Descriptor.Availability == InputDeviceAvailability.PermissionDenied)
            throw new LinuxInputException(new InputFault(InputErrorCategory.PermissionDenied, "Linux mouse event device permission denied. Check input group membership, udev rules, container device pass-through, or seat-broker policy.", null, null, "evdev"));

        // A device that matched the mouse kind is either a relative mouse or an
        // absolute touchpad; prefer relative when the device reports both.
        LinuxPointerMotionMode mode = device.Capabilities.IsMouse
            ? LinuxPointerMotionMode.Relative
            : LinuxPointerMotionMode.AbsoluteTouchpad;

        LinuxMouseInputDevice mouse = new(device.Descriptor, options, device.EventPath, device.EventName, _options.PollTimeoutMilliseconds, _clock, mode);
        await mouse.OpenAsync(cancellationToken).ConfigureAwait(false);
        return mouse;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=7; CL=5; Fingerprint=098DC7
    // Hairs-Human:        PENDING
    private LinuxEvdevDeviceInfo ResolveDevice(InputDeviceDescriptor descriptor) =>
        _cache.Resolve(descriptor.Id) ?? throw new LinuxInputException(new InputFault(InputErrorCategory.DeviceNotFound,
            "Linux mouse event device was not found.", null, null, "evdev"));
}
