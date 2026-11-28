// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   7
// Annotated:        7/7
// Exempt:           4
// Human-reviewed:   0/7
// IP risk:          Low
// Security risk:    High
// Criteria:         4/4
// Resource impact:  3/10 max
// Unverified:       7
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;
using Broiler.Input.Windows;

namespace Broiler.Input.Microphone.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=42C5E9
// Hairs-Falsified-If: If concurrent RefreshDevicesAsync calls mutate _knownDevices and _knownDefaults without synchronization, or if device opening fails to validate live OS state.
// Hairs-Human:        PENDING
[SupportedOSPlatform("windows")]
public sealed class WindowsMicrophoneProvider(IInputClock? clock = null, IInputDiagnosticSink? diagnostics = null) : IMicrophoneInputProvider, IInputDeviceWatcher
{
    private readonly IInputClock _clock = clock ?? WindowsInputClock.Shared;
    private readonly IInputDiagnosticSink _diagnostics = diagnostics ?? NullInputDiagnosticSink.Shared;
    private readonly Dictionary<InputDeviceId, InputDeviceDescriptor> _knownDevices = [];
    private readonly Dictionary<MicrophoneEndpointRole, InputDeviceId> _knownDefaults = [];

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=4910EE
    // Hairs-Human:        PENDING
    public event Action<InputDeviceChange>? DeviceChanged;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=EF611A
    // Hairs-Falsified-If: If cancellation is ignored during synchronous EnumerateCaptureDevices execution or COM enumeration throws an unhandled non-InputMicrophoneException.
    // Hairs-Human:        PENDING
    public ValueTask<IReadOnlyList<InputDeviceDescriptor>> GetDevicesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<InputDeviceDescriptor> devices = WindowsMicrophoneEndpointEnumerator.EnumerateCaptureDevices();
        return ValueTask.FromResult(devices);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=7; CL=5; Fingerprint=8EE1DC
    // Hairs-Falsified-If: If concurrent RefreshDevicesAsync calls race on _knownDevices and _knownDefaults across the await boundary, or if duplicate device IDs cause ToDictionary to throw.
    // Hairs-Human:        PENDING
    public async ValueTask RefreshDevicesAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InputDeviceDescriptor> current = await GetDevicesAsync(cancellationToken).ConfigureAwait(false);
        Dictionary<InputDeviceId, InputDeviceDescriptor> currentById = current.ToDictionary(static descriptor => descriptor.Id);

        foreach (InputDeviceDescriptor descriptor in current)
        {
            if (!_knownDevices.TryGetValue(descriptor.Id, out InputDeviceDescriptor? previous))
            {
                RaiseDeviceChanged(InputDeviceChangeKind.Added, descriptor);
            }
            else if (previous.DisplayName != descriptor.DisplayName ||
                     previous.Availability != descriptor.Availability ||
                     !CapabilitiesMatch(previous.Capabilities, descriptor.Capabilities))
            {
                RaiseDeviceChanged(InputDeviceChangeKind.Changed, descriptor);
            }
        }

        foreach (InputDeviceDescriptor removed in _knownDevices.Values)
        {
            if (!currentById.ContainsKey(removed.Id))
                RaiseDeviceChanged(InputDeviceChangeKind.Removed, removed);
        }

        foreach (MicrophoneEndpointRole role in Enum.GetValues<MicrophoneEndpointRole>())
        {
            InputDeviceDescriptor? currentDefault = WindowsMicrophoneEndpointEnumerator.TryGetDefaultCaptureDevice(role);
            if (currentDefault is null)
                continue;

            if (!_knownDefaults.TryGetValue(role, out InputDeviceId previousDefault) ||
                previousDefault != currentDefault.Id)
            {
                _knownDefaults[role] = currentDefault.Id;
                RaiseDeviceChanged(InputDeviceChangeKind.DefaultChanged, currentDefault);
            }
        }

        _knownDevices.Clear();
        foreach (InputDeviceDescriptor descriptor in current)
            _knownDevices[descriptor.Id] = descriptor;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=BA3590
    // Hairs-Falsified-If: If validation accepts a non-microphone or unavailable descriptor, or if stale descriptor availability allows opening a removed or inaccessible endpoint.
    // Hairs-Human:        PENDING
    public ValueTask<MicrophoneInputDevice> OpenAsync(InputDeviceDescriptor descriptor,
        MicrophoneOpenOptions options, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        ArgumentNullException.ThrowIfNull(descriptor);
        ArgumentNullException.ThrowIfNull(options);

        if (descriptor.Kind != InputKind.Microphone)
            throw new ArgumentException("Windows microphone providers only open microphone descriptors.", nameof(descriptor));

        if (descriptor.Availability != InputDeviceAvailability.Available)
            throw new InvalidOperationException("The selected microphone endpoint is not available.");

        MicrophoneInputDevice device = new WindowsMicrophoneInputDevice(descriptor, options, _clock, _diagnostics);
        return ValueTask.FromResult(device);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=9337BC
    // Hairs-Human:        PENDING
    private static bool CapabilitiesMatch(IReadOnlyList<InputCapability> previous, IReadOnlyList<InputCapability> current)
    {
        if (previous.Count != current.Count)
            return false;

        for (int index = 0; index < previous.Count; index++)
        {
            if (previous[index] != current[index])
                return false;
        }

        return true;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=3AA727
    // Hairs-Human:        PENDING
    private void RaiseDeviceChanged(InputDeviceChangeKind kind, InputDeviceDescriptor descriptor) => 
        DeviceChanged?.Invoke(new InputDeviceChange(kind, descriptor, _clock.GetTimestamp()));
}
