// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   14
// Annotated:        14/14
// Exempt:           4
// Human-reviewed:   0/14
// IP risk:          Low
// Security risk:    Critical
// Criteria:         8/8
// Resource impact:  4/10 max
// Unverified:       14
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.Input.Windows;
using Broiler.Native.Windows;
using Broiler.Native.Windows.Wasapi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;

namespace Broiler.Input.Microphone.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=2703DC
// Hairs-Falsified-If: If any COM interface, PropVariant, or CoTaskMem string pointer fails to be released or freed on an exception path, or if COM interop marshaling mismatches native WASAPI signatures.
// Hairs-Human:        PENDING
[SupportedOSPlatform("windows")]
internal static class WindowsMicrophoneEndpointEnumerator
{
    private const string EndpointIdCapability = "windows.wasapi.endpoint-id";
    private const string CaptureModeCapability = "microphone.capture.mode";
    private const string CaptureModeValue = "wasapi-shared-event";
    private const ushort PropVariantString = 31;

    // Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=1A766F
    // Hairs-Human:        PENDING
    private static readonly PropertyKey FriendlyNameKey = new(new Guid("A45C254E-DF1C-4EFD-8020-67D146A850E0"), 14);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=A2101F
    // Hairs-Falsified-If: If collection or device COM references leak on failure or count exceeds int.MaxValue causing a negative capacity ArgumentOutOfRangeException.
    // Hairs-Human:        PENDING
    public static IReadOnlyList<InputDeviceDescriptor> EnumerateCaptureDevices()
    {
        using WindowsComApartmentScope apartment = WindowsComApartmentScope.Enter(
            static hresult => WindowsMicrophoneFaults.CreateException(hresult, "COM initialization failed."));
        object? enumeratorObject = null;
        IMMDeviceCollection? collection = null;

        try
        {
            IMMDeviceEnumerator enumerator = CreateEnumerator(out enumeratorObject);
            Dictionary<MicrophoneEndpointRole, string> defaults = GetDefaultEndpointIds(enumerator);

            int result = enumerator.EnumAudioEndpoints(EDataFlow.Capture, DeviceState.Active, out collection);
            WindowsMicrophoneFaults.ThrowIfFailed(result, "Microphone endpoint enumeration failed.");

            result = collection.GetCount(out uint count);
            WindowsMicrophoneFaults.ThrowIfFailed(result, "Microphone endpoint count failed.");

            List<InputDeviceDescriptor> devices = new((int)count);
            for (uint index = 0; index < count; index++)
            {
                WindowsMicrophoneFaults.ThrowIfFailed(collection.Item(index, out IMMDevice device), "Microphone endpoint lookup failed.");
                try
                {
                    devices.Add(CreateDescriptor(device, defaults));
                }
                finally
                {
                    WindowsComInterop.Release(device);
                }
            }

            return devices;
        }
        finally
        {
            WindowsComInterop.Release(collection);
            WindowsComInterop.Release(enumeratorObject);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=EBF2C2
    // Hairs-Falsified-If: If device or enumeratorObject COM references fail to be released on error paths or E_NOTFOUND handling masks an unexpected COM failure.
    // Hairs-Human:        PENDING
    public static InputDeviceDescriptor? TryGetDefaultCaptureDevice(MicrophoneEndpointRole role)
    {
        using WindowsComApartmentScope apartment = WindowsComApartmentScope.Enter(
            static hresult => WindowsMicrophoneFaults.CreateException(hresult, "COM initialization failed."));
        object? enumeratorObject = null;
        IMMDevice? device = null;

        try
        {
            IMMDeviceEnumerator enumerator = CreateEnumerator(out enumeratorObject);
            int result = enumerator.GetDefaultAudioEndpoint(EDataFlow.Capture, ToRole(role), out device);
            if (result == ComNative.E_NOTFOUND)
                return null;

            WindowsMicrophoneFaults.ThrowIfFailed(result, "Default microphone endpoint lookup failed.");
            return CreateDescriptor(device, new Dictionary<MicrophoneEndpointRole, string> { [role] = GetDeviceId(device) });
        }
        finally
        {
            WindowsComInterop.Release(device);
            WindowsComInterop.Release(enumeratorObject);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B33766
    // Hairs-Human:        PENDING
    public static string? GetNativeEndpointId(InputDeviceDescriptor descriptor)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        return descriptor.Capabilities.FirstOrDefault(static capability => capability.Name == EndpointIdCapability).Value;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=A746BA
    // Hairs-Falsified-If: If GetDefaultAudioEndpoint or GetDevice throws after CreateEnumerator succeeds without the caller releasing enumeratorObject, leaking the COM enumerator.
    // Hairs-Human:        PENDING
    public static IMMDevice GetDevice(InputDeviceDescriptor descriptor, MicrophoneEndpointRole role, out object? enumeratorObject)
    {
        IMMDeviceEnumerator enumerator = CreateEnumerator(out enumeratorObject);
        string? endpointId = GetNativeEndpointId(descriptor);
        int result;

        if (string.IsNullOrWhiteSpace(endpointId))
        {
            result = enumerator.GetDefaultAudioEndpoint(EDataFlow.Capture, ToRole(role), out IMMDevice defaultDevice);
            WindowsMicrophoneFaults.ThrowIfFailed(result, "Default microphone endpoint lookup failed.");
            return defaultDevice;
        }

        result = enumerator.GetDevice(endpointId, out IMMDevice device);
        WindowsMicrophoneFaults.ThrowIfFailed(result, "Microphone endpoint lookup failed.");

        return device;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=9FFB1A
    // Hairs-Falsified-If: If CoCreateInstance returns a non-zero pointer that WindowsComInterop.Wrap fails to wrap without releasing enumeratorPointer, leaking the native COM reference.
    // Hairs-Human:        PENDING
    private static IMMDeviceEnumerator CreateEnumerator(out object? enumeratorObject)
    {
        Guid classId = WindowsWasapiNative.MMDeviceEnumeratorClassId;
        Guid interfaceId = WindowsWasapiNative.IMMDeviceEnumeratorId;

        // The raw-pointer overload: an object from the built-in COM marshaller cannot be
        // cast to the source-generated IMMDeviceEnumerator.
        int result = ComNative.CoCreateInstance(in classId, IntPtr.Zero, ComNative.CLSCTX_INPROC_SERVER,
                in interfaceId, out IntPtr enumeratorPointer);

        WindowsMicrophoneFaults.ThrowIfFailed(result, "MMDeviceEnumerator activation failed.");

        IMMDeviceEnumerator enumerator = WindowsComInterop.Wrap<IMMDeviceEnumerator>(enumeratorPointer)
            ?? throw WindowsMicrophoneFaults.CreateException(unchecked((int)0x80004002), "MMDeviceEnumerator interface activation failed.");

        enumeratorObject = enumerator;
        return enumerator;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=B21B78
    // Hairs-Falsified-If: If GetDefaultAudioEndpoint returns a non-null COM reference when HRESULT < 0 or succeeds with a null endpoint causing GetDeviceId to dereference null.
    // Hairs-Human:        PENDING
    private static Dictionary<MicrophoneEndpointRole, string> GetDefaultEndpointIds(IMMDeviceEnumerator enumerator)
    {
        Dictionary<MicrophoneEndpointRole, string> defaults = [];
        foreach (MicrophoneEndpointRole role in Enum.GetValues<MicrophoneEndpointRole>())
        {
            IMMDevice? endpoint = null;
            try
            {
                int result = enumerator.GetDefaultAudioEndpoint(EDataFlow.Capture, ToRole(role), out endpoint);
                if (result >= 0)
                    defaults[role] = GetDeviceId(endpoint);
            }
            finally
            {
                WindowsComInterop.Release(endpoint);
            }
        }

        return defaults;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=63468D
    // Hairs-Human:        PENDING
    private static InputDeviceDescriptor CreateDescriptor(IMMDevice device, IReadOnlyDictionary<MicrophoneEndpointRole, string> defaults)
    {
        string endpointId = GetDeviceId(device);
        string displayName = GetFriendlyName(device) ?? endpointId;
        List<InputCapability> capabilities =
        [
            new(EndpointIdCapability, endpointId),
            new(CaptureModeCapability, CaptureModeValue),
        ];

        foreach (KeyValuePair<MicrophoneEndpointRole, string> entry in defaults)
        {
            if (StringComparer.Ordinal.Equals(entry.Value, endpointId))
                capabilities.Add(new InputCapability($"microphone.default.{entry.Key.ToString().ToLowerInvariant()}", "true"));
        }

        InputDeviceAvailability availability = GetAvailability(device);
        return new InputDeviceDescriptor(InputDeviceId.FromOpaqueValue(ToStableInputId(endpointId)), InputKind.Microphone,
            displayName, availability, capabilities);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=084236
    // Hairs-Falsified-If: If device.GetId leaves id non-zero on failure without freeing or if id is not a null-terminated UTF-16 string causing Marshal.PtrToStringUni to read out of bounds.
    // Hairs-Human:        PENDING
    private static string GetDeviceId(IMMDevice device)
    {
        WindowsMicrophoneFaults.ThrowIfFailed(device.GetId(out IntPtr id), "Microphone endpoint id lookup failed.");

        try
        {
            return Marshal.PtrToStringUni(id)
                ?? throw WindowsMicrophoneFaults.CreateException(unchecked((int)0x80004003), "Microphone endpoint id lookup returned no id.");
        }
        finally
        {
            ComNative.CoTaskMemFree(id);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=FA7743
    // Hairs-Falsified-If: If PropVariant.ValueType is zero while holding native resources or PointerValue is invalid or non-null-terminated for PropVariantString, causing a PropVariantClear leak or invalid read.
    // Hairs-Human:        PENDING
    private static string? GetFriendlyName(IMMDevice device)
    {
        IPropertyStore? propertyStore = null;
        PropVariant value = default;

        try
        {
            int openResult = device.OpenPropertyStore(StorageAccess.Read, out propertyStore);
            if (openResult < 0)
                return null;

            PropertyKey key = FriendlyNameKey;
            int valueResult = propertyStore.GetValue(ref key, out value);
            if (valueResult < 0 || value.ValueType != PropVariantString || value.PointerValue == IntPtr.Zero)
                return null;

            return Marshal.PtrToStringUni(value.PointerValue);
        }
        finally
        {
            if (value.ValueType != 0)
                _ = WindowsWasapiNative.PropVariantClear(ref value);

            WindowsComInterop.Release(propertyStore);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F42787
    // Hairs-Human:        PENDING
    private static InputDeviceAvailability GetAvailability(IMMDevice device)
    {
        int result = device.GetState(out DeviceState state);
        if (result < 0)
            return InputDeviceAvailability.Unknown;

        return (state & DeviceState.Active) != 0 ? InputDeviceAvailability.Available : InputDeviceAvailability.Unavailable;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=3A800D
    // Hairs-Human:        PENDING
    private static string ToStableInputId(string endpointId)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(endpointId));
        string suffix = Convert.ToHexString(hash, 0, 12).ToLowerInvariant();
        
        return $"windows:wasapi:microphone:{suffix}";
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=91F3C0
    // Hairs-Human:        PENDING
    private static ERole ToRole(MicrophoneEndpointRole role) => role switch
    {
        MicrophoneEndpointRole.Console => ERole.Console,
        MicrophoneEndpointRole.Multimedia => ERole.Multimedia,
        MicrophoneEndpointRole.Communications => ERole.Communications,
        _ => throw new ArgumentOutOfRangeException(nameof(role)),
    };
}
