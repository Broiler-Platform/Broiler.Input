// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   9
// Annotated:        9/9
// Exempt:           4
// Human-reviewed:   0/9
// IP risk:          Low
// Security risk:    High
// Criteria:         7/7
// Resource impact:  3/10 max
// Unverified:       9
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Broiler.Input.Android;

/// <summary>
/// Shared discovery and lifecycle behavior for the Android input providers.
/// </summary>
/// <remarks>
/// Android has no equivalent of the evdev sysfs scan the Linux providers use: only the Activity can
/// enumerate <c>InputDevice.getDeviceIds()</c> and observe
/// <c>InputManager.InputDeviceListener</c> callbacks. So discovery here is host-driven — the host
/// calls <see cref="RegisterDevice"/> and <see cref="RemoveDevice"/>, and the provider turns those
/// into the same <see cref="InputDeviceChange"/> notifications every other provider emits.
/// </remarks>
// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=7; CL=5; Fingerprint=AA6C04
// Hairs-Falsified-If: Concurrent RegisterDevice or RemoveDevice calls invoke DeviceChanged outside _gate out of order with _descriptors/_openDevices state, or open devices in _openDevices are leaked when the provider is abandoned without disposal.
// Hairs-Human:        PENDING
public abstract class AndroidInputProvider<TDevice, TOptions>(AndroidUptimeInputClock? clock = null) :
    IInputProvider<TDevice, TOptions>, IInputDeviceWatcher where TDevice : InputDevice
{
    private readonly Dictionary<InputDeviceId, InputDeviceDescriptor> _descriptors = [];
    private readonly Dictionary<InputDeviceId, TDevice> _openDevices = [];
    private readonly Lock _gate = new();

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=4910EE
    // Hairs-Human:        PENDING
    public event Action<InputDeviceChange>? DeviceChanged;

    protected AndroidUptimeInputClock Clock { get; } = clock ?? new AndroidUptimeInputClock();

    /// <summary>
    /// Adds or updates a device descriptor. Returns true when the descriptor is new, false when it
    /// replaced an existing entry for the same id.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=7; CL=5; Fingerprint=9908F4
    // Hairs-Falsified-If: Locking _gate around _descriptors update while invoking DeviceChanged outside the lock allows concurrent RegisterDevice/RemoveDevice calls to reorder event delivery relative to dictionary state.
    // Hairs-Human:        PENDING
    public bool RegisterDevice(InputDeviceDescriptor descriptor)
    {
        ArgumentNullException.ThrowIfNull(descriptor);

        bool added;
        lock (_gate)
        {
            added = _descriptors.TryAdd(descriptor.Id, descriptor);
            if (!added)
                _descriptors[descriptor.Id] = descriptor;
        }

        DeviceChanged?.Invoke(new InputDeviceChange(added ? InputDeviceChangeKind.Added : InputDeviceChangeKind.Changed,
            descriptor, Clock.GetTimestamp()));

        return added;
    }

    /// <summary>
    /// Removes a device. Any open device for that id is marked unavailable with a device-removed
    /// fault rather than being left running against hardware that is gone.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=7; CL=5; Fingerprint=E24FF0
    // Hairs-Falsified-If: Releasing _gate before NotifyRemoved and DeviceChanged allows concurrent RegisterDevice or OpenAsync calls to observe stale removal ordering or miss a newly registered device with the same id.
    // Hairs-Human:        PENDING
    public bool RemoveDevice(InputDeviceId id)
    {
        InputDeviceDescriptor? descriptor;
        TDevice? openDevice;

        lock (_gate)
        {
            if (!_descriptors.Remove(id, out descriptor))
                return false;

            _openDevices.Remove(id, out openDevice);
        }

        if (openDevice is IAndroidInputDevice removable && openDevice.State != InputDeviceState.Disposed)
        {
            try
            {
                removable.NotifyRemoved(AndroidInputFaults.DeviceRemoved(id));
            }
            catch (ObjectDisposedException) when (openDevice.State == InputDeviceState.Disposed)
            {
                // The owner disposed the device concurrently with removal.
            }
        }

        DeviceChanged?.Invoke(new InputDeviceChange(InputDeviceChangeKind.Removed,
            new InputDeviceDescriptor(id, descriptor!.Kind, descriptor.DisplayName, InputDeviceAvailability.Removed),
            Clock.GetTimestamp()));

        return true;
    }

    /// <summary>
    /// Tells every open device that input capture ended. The host calls this from
    /// <c>onPause</c>, on window-focus loss, and when a parent view intercepts a gesture.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=7; CL=5; Fingerprint=41B5F2
    // Hairs-Falsified-If: Snapshotting _openDevices under _gate and calling NotifyCaptureLost outside the lock can invoke capture-lost on a device being concurrently removed or disposed if state transitions outside the lock.
    // Hairs-Human:        PENDING
    public void NotifyCaptureLost(string reason = "capture lost")
    {
        TDevice[] devices;
        lock (_gate)
            devices = [.. _openDevices.Values];

        foreach (TDevice device in devices)
        {
            if (device is IAndroidInputDevice capturable && device.State != InputDeviceState.Disposed)
            {
                try
                {
                    capturable.NotifyCaptureLost(reason);
                }
                catch (ObjectDisposedException) when (device.State == InputDeviceState.Disposed)
                {
                    // A snapshot may outlive an owner's device.
                }
            }
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=7; CL=5; Fingerprint=62D7E0
    // Hairs-Falsified-If: Locking _gate fails to synchronize _descriptors snapshot or throws when GetDevicesAsync contends with concurrent device registration or removal.
    // Hairs-Human:        PENDING
    public ValueTask<IReadOnlyList<InputDeviceDescriptor>> GetDevicesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_gate)
            return ValueTask.FromResult<IReadOnlyList<InputDeviceDescriptor>>([.. _descriptors.Values]);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=824BCA
    // Hairs-Falsified-If: Creating the device outside _gate races with RemoveDevice or concurrent OpenAsync, or disposing the raced device inside _gate deadlocks or leaks if CreateDevice partially allocates resources.
    // Hairs-Human:        PENDING
    public ValueTask<TDevice> OpenAsync(InputDeviceDescriptor descriptor, TOptions options, 
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        cancellationToken.ThrowIfCancellationRequested();

        lock (_gate)
        {
            if (!_descriptors.ContainsKey(descriptor.Id))
                throw new InvalidOperationException(AndroidInputFaults.DeviceNotFound(descriptor.Id).Message);

            if (TryGetOpenDevice(descriptor.Id, out TDevice? existing))
                return ValueTask.FromResult(existing!);
        }

        TDevice device = CreateDevice(descriptor, options);

        lock (_gate)
        {
            if (!_descriptors.ContainsKey(descriptor.Id))
            {
                device.Dispose();
                throw new InvalidOperationException(AndroidInputFaults.DeviceNotFound(descriptor.Id).Message);
            }

            // Another caller may have opened the same descriptor while the device was being
            // constructed; keep one device per id so contact tracking is not split across two.
            if (TryGetOpenDevice(descriptor.Id, out TDevice? raced))
            {
                device.Dispose();
                return ValueTask.FromResult(raced!);
            }

            _openDevices[descriptor.Id] = device;
        }

        return ValueTask.FromResult(device);
    }

    /// <summary>Returns the open device for an id, if one exists.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=7; CL=5; Fingerprint=5FFFEE
    // Hairs-Falsified-If: Reading device.State and removing disposed entries from _openDevices under _gate races with concurrent disposal or causes lock-reentrancy issues when called from OpenAsync.
    // Hairs-Human:        PENDING
    public bool TryGetOpenDevice(InputDeviceId id, out TDevice? device)
    {
        lock (_gate)
        {
            if (_openDevices.TryGetValue(id, out device))
            {
                if (device.State != InputDeviceState.Disposed)
                    return true;

                _openDevices.Remove(id);
            }

            device = null;
            return false;
        }
    }

    /// <summary>Creates the concrete device for a descriptor.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=6ABD7E
    // Hairs-Human:        PENDING
    protected abstract TDevice CreateDevice(InputDeviceDescriptor descriptor, TOptions options);
}
