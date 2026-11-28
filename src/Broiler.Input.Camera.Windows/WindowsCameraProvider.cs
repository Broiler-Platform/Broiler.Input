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

namespace Broiler.Input.Camera.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=72A28D
// Hairs-Falsified-If: Concurrent RefreshDevicesAsync calls race on the unsynchronized _knownDevices dictionary or OS device enumeration/opening leaks native camera handles.
// Hairs-Human:        PENDING
[SupportedOSPlatform("windows")]
public sealed class WindowsCameraProvider(IInputClock? clock = null, IInputDiagnosticSink? diagnostics = null) : ICameraInputProvider, IInputDeviceWatcher
{
    private readonly IInputClock _clock = clock ?? WindowsInputClock.Shared;
    private readonly IInputDiagnosticSink _diagnostics = diagnostics ?? NullInputDiagnosticSink.Shared;
    private readonly Dictionary<InputDeviceId, InputDeviceDescriptor> _knownDevices = [];

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=4910EE
    // Hairs-Human:        PENDING
    public event Action<InputDeviceChange>? DeviceChanged;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=655987
    // Hairs-Falsified-If: WindowsCameraDeviceEnumerator.EnumerateVideoDevices leaks Media Foundation activation handles or ignores cancellation during OS camera enumeration.
    // Hairs-Human:        PENDING
    public ValueTask<IReadOnlyList<InputDeviceDescriptor>> GetDevicesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<InputDeviceDescriptor> devices = WindowsCameraDeviceEnumerator.EnumerateVideoDevices();

        return ValueTask.FromResult(devices);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=7; CL=5; Fingerprint=D08E9B
    // Hairs-Falsified-If: Concurrent RefreshDevicesAsync calls race on _knownDevices across the GetDevicesAsync await or duplicate device IDs cause ToDictionary to throw.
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

        _knownDevices.Clear();

        foreach (InputDeviceDescriptor descriptor in current)
            _knownDevices[descriptor.Id] = descriptor;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=626C00
    // Hairs-Falsified-If: Descriptor kind or availability checks are bypassed or WindowsCameraInputDevice construction leaks partial session resources on error.
    // Hairs-Human:        PENDING
    public ValueTask<CameraInputDevice> OpenAsync(InputDeviceDescriptor descriptor, CameraOpenOptions options,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        ArgumentNullException.ThrowIfNull(descriptor);
        ArgumentNullException.ThrowIfNull(options);

        if (descriptor.Kind != InputKind.Camera)
            throw new ArgumentException("Windows camera providers only open camera descriptors.", nameof(descriptor));

        if (descriptor.Availability != InputDeviceAvailability.Available)
            throw new InvalidOperationException("The selected camera is not available.");

        CameraInputDevice device = new WindowsCameraInputDevice(descriptor, options, _clock, _diagnostics);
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
