// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           2
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    High
// Criteria:         4/4
// Resource impact:  3/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Broiler.Input.Linux;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=14DDDC
// Hairs-Falsified-If: _gate synchronization fails to serialize _devices updates or stale snapshots cause duplicate or missed InputDeviceChange notifications across concurrent Discover/Resolve/Refresh calls.
// Hairs-Human:        PENDING
internal sealed class LinuxEvdevDeviceCache(LinuxEvdevDeviceKind kind, LinuxEvdevProviderOptions options)
{
    private readonly Lock _gate = new();
    private Dictionary<InputDeviceId, LinuxEvdevDeviceInfo> _devices = [];

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=05B6B6
    // Hairs-Falsified-If: Discover overwrites _devices under _gate with an out-of-order snapshot if concurrent Discover calls complete out of sequence or throw on duplicate InputDeviceId keys.
    // Hairs-Human:        PENDING
    public IReadOnlyList<LinuxEvdevDeviceInfo> Discover()
    {
        IReadOnlyList<LinuxEvdevDeviceInfo> current = LinuxEvdevDeviceDiscovery.Discover(kind, options);
        lock (_gate)
            _devices = current.ToDictionary(static device => device.Descriptor.Id);
        return current;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=A07164
    // Hairs-Falsified-If: Lock-drop between the initial _devices check, Discover(), and the second lookup allows another thread's Discover() or stale cache state to miss or return an outdated device.
    // Hairs-Human:        PENDING
    public LinuxEvdevDeviceInfo? Resolve(InputDeviceId id)
    {
        lock (_gate)
        {
            if (_devices.TryGetValue(id, out LinuxEvdevDeviceInfo? device))
                return device;
        }

        Discover();
        lock (_gate)
            return _devices.GetValueOrDefault(id);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=507981
    // Hairs-Falsified-If: Concurrent Refresh or Discover calls between reading previous under _gate and calling Discover() cause lost or duplicated Added/Changed/Removed notifications.
    // Hairs-Human:        PENDING
    public void Refresh(IInputClock clock, Action<InputDeviceChange> changed)
    {
        Dictionary<InputDeviceId, LinuxEvdevDeviceInfo> previous;
        lock (_gate) previous = _devices;
        IReadOnlyList<LinuxEvdevDeviceInfo> current = Discover();
        HashSet<InputDeviceId> currentIds = [];

        foreach (LinuxEvdevDeviceInfo device in current)
        {
            InputDeviceDescriptor descriptor = device.Descriptor;
            currentIds.Add(descriptor.Id);
            changed(new InputDeviceChange(previous.ContainsKey(descriptor.Id)
                ? InputDeviceChangeKind.Changed : InputDeviceChangeKind.Added, descriptor, clock.GetTimestamp()));
        }

        foreach ((InputDeviceId id, LinuxEvdevDeviceInfo device) in previous)
        {
            if (!currentIds.Contains(id))
                changed(new InputDeviceChange(InputDeviceChangeKind.Removed,
                    new InputDeviceDescriptor(id, device.Descriptor.Kind, device.Descriptor.DisplayName,
                        InputDeviceAvailability.Removed), clock.GetTimestamp()));
        }
    }
}
