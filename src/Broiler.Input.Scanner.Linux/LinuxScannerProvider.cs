// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   14
// Annotated:        14/14
// Exempt:           8
// Human-reviewed:   0/14
// IP risk:          Low
// Security risk:    High
// Criteria:         4/4
// Resource impact:  3/10 max
// Unverified:       14
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.Input.Linux;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Broiler.Input.Scanner.Linux;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=FC5A28
// Hairs-Falsified-If: Fails if concurrent RefreshDevicesAsync calls race on _knownDevices (which is not guarded by _gate) or if DiscoverDevices leaks SANE init/exit state across threads.
// Hairs-Human:        PENDING
public sealed class LinuxScannerProvider : IScannerInputProvider, IInputDeviceWatcher
{
    internal const string SourceKindCapability = "scanner.capture.source";
    internal const string SourceKindValue = "sane";

    private readonly ILinuxSaneInterop _interop;
    private readonly IInputClock _clock;
    private readonly IInputDiagnosticSink _diagnostics;
    private readonly Dictionary<InputDeviceId, InputDeviceDescriptor> _knownDevices = [];
    private readonly Dictionary<InputDeviceId, string> _deviceNamesById = [];
    private readonly Lock _gate = new();

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=82913C
    // Hairs-Human:        PENDING
    public LinuxScannerProvider(IInputClock? clock = null, IInputDiagnosticSink? diagnostics = null)
        : this(NativeLinuxSaneInterop.Shared, clock, diagnostics)
    {
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=BFD87C
    // Hairs-Human:        PENDING
    internal LinuxScannerProvider(
        ILinuxSaneInterop interop,
        IInputClock? clock = null,
        IInputDiagnosticSink? diagnostics = null)
    {
        _interop = interop ?? throw new ArgumentNullException(nameof(interop));
        _clock = clock ?? StopwatchInputClock.Shared;
        _diagnostics = diagnostics ?? NullInputDiagnosticSink.Shared;
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=4910EE
    // Hairs-Human:        PENDING
    public event Action<InputDeviceChange>? DeviceChanged;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=C3904D
    // Hairs-Human:        PENDING
    public static LinuxInputNativeLibraryStatus CheckDependencies() =>
        LinuxInputNativeLibraryProbe.Check(LinuxInputNativeLibraryProbe.Sane);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=A1BAA9
    // Hairs-Human:        PENDING
    public ValueTask<IReadOnlyList<InputDeviceDescriptor>> GetDevicesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<InputDeviceDescriptor> descriptors = DiscoverDevices();
        return ValueTask.FromResult(descriptors);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; CS=7; CL=5; Fingerprint=938544
    // Hairs-Human:        PENDING
    public async ValueTask RefreshDevicesAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InputDeviceDescriptor> current = await GetDevicesAsync(cancellationToken).ConfigureAwait(false);
        Dictionary<InputDeviceId, InputDeviceDescriptor> currentById = current.ToDictionary(static d => d.Id);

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

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=7; CL=5; Fingerprint=4E3BFB
    // Hairs-Falsified-If: Fails if descriptor validation allows a non-available or mismatched device to be opened, or if ResolveBackendDeviceName returns a stale name after device reconnection.
    // Hairs-Human:        PENDING
    public ValueTask<ScannerInputDevice> OpenAsync(
        InputDeviceDescriptor descriptor,
        ScannerOpenOptions options,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(descriptor);
        ArgumentNullException.ThrowIfNull(options);

        if (descriptor.Kind != InputKind.Scanner)
            throw new ArgumentException("Linux scanner providers only open scanner descriptors.", nameof(descriptor));

        if (descriptor.Availability != InputDeviceAvailability.Available)
            throw new InvalidOperationException("The selected scanner is not available.");

        string? deviceName = ResolveBackendDeviceName(descriptor.Id);
        if (string.IsNullOrWhiteSpace(deviceName))
            throw LinuxScannerFaults.CreateException(SaneStatus.Inval, "Selected SANE scanner device was not found.");

        ScannerInputDevice device = new LinuxScannerInputDevice(descriptor, deviceName, options, _interop, _clock, _diagnostics);
        return ValueTask.FromResult(device);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=3C2B2E
    // Hairs-Human:        PENDING
    internal static string ToStableInputId(string backendDeviceName)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(backendDeviceName));
        string suffix = Convert.ToHexString(hash, 0, 12).ToLowerInvariant();
        return $"linux:sane:scanner:{suffix}";
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=7; CL=5; Fingerprint=C9AC0F
    // Hairs-Falsified-If: Fails if concurrent DiscoverDevices calls invoke _interop.Init/_interop.Exit without synchronization or if _interop.GetDevices throws/fails leaving _deviceNamesById stale.
    // Hairs-Human:        PENDING
    private IReadOnlyList<InputDeviceDescriptor> DiscoverDevices()
    {
        SaneStatus initStatus = _interop.Init(out _);
        if (initStatus != SaneStatus.Good)
            return [];

        try
        {
            SaneStatus status = _interop.GetDevices(localOnly: false, out IReadOnlyList<SaneDeviceInfo> saneDevices);
            if (status != SaneStatus.Good || saneDevices.Count == 0)
                return [];

            List<InputDeviceDescriptor> descriptors = new(saneDevices.Count);
            lock (_gate)
            {
                _deviceNamesById.Clear();
                foreach (SaneDeviceInfo info in saneDevices)
                {
                    if (string.IsNullOrWhiteSpace(info.Name))
                        continue;

                    InputDeviceId id = InputDeviceId.FromOpaqueValue(ToStableInputId(info.Name));
                    _deviceNamesById[id] = info.Name;

                    string displayName = BuildDisplayName(info);
                    List<InputCapability> capabilities = [new(SourceKindCapability, SourceKindValue)];
                    if (!string.IsNullOrWhiteSpace(info.Vendor))
                        capabilities.Add(new InputCapability("scanner.vendor", info.Vendor));
                    if (!string.IsNullOrWhiteSpace(info.Model))
                        capabilities.Add(new InputCapability("scanner.model", info.Model));
                    if (!string.IsNullOrWhiteSpace(info.Type))
                        capabilities.Add(new InputCapability("scanner.type", info.Type));

                    descriptors.Add(new InputDeviceDescriptor(id, InputKind.Scanner, displayName, InputDeviceAvailability.Available, capabilities));
                }
            }

            return descriptors;
        }
        finally
        {
            _interop.Exit();
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=7; CL=5; Fingerprint=BF5B3A
    // Hairs-Falsified-If: Fails if concurrent DiscoverDevices calls clear _deviceNamesById between the fallback discovery and the second lock acquisition, causing a valid device ID lookup to return null.
    // Hairs-Human:        PENDING
    private string? ResolveBackendDeviceName(InputDeviceId id)
    {
        lock (_gate)
        {
            if (_deviceNamesById.TryGetValue(id, out string? cached))
                return cached;
        }

        _ = DiscoverDevices();

        lock (_gate)
        {
            return _deviceNamesById.TryGetValue(id, out string? discovered) ? discovered : null;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=B4B356
    // Hairs-Human:        PENDING
    private static string BuildDisplayName(SaneDeviceInfo info)
    {
        if (!string.IsNullOrWhiteSpace(info.Vendor) && !string.IsNullOrWhiteSpace(info.Model))
            return $"{info.Vendor} {info.Model}";

        if (!string.IsNullOrWhiteSpace(info.Model))
            return info.Model;

        if (!string.IsNullOrWhiteSpace(info.Vendor))
            return info.Vendor;

        return "Linux SANE Scanner";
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
