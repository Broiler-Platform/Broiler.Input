// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   14
// Annotated:        14/14
// Exempt:           5
// Human-reviewed:   0/14
// IP risk:          Low
// Security risk:    Critical
// Criteria:         9/9
// Resource impact:  4/10 max
// Unverified:       14
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.Input.Windows;
using Broiler.Native.Windows;
using Broiler.Native.Windows.MediaFoundation;
using Broiler.Native.Windows.MediaFoundation.Capture;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;

namespace Broiler.Input.Camera.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=9E9473
// Hairs-Falsified-If: COM activate objects, attribute stores, or CoTaskMem native allocations leak during enumeration or device activation.
// Hairs-Human:        PENDING
[SupportedOSPlatform("windows")]
internal static class WindowsCameraDeviceEnumerator
{
    private const string SymbolicLinkCapability = "windows.mediafoundation.symbolic-link";
    private const string SourceKindCapability = "camera.capture.source";
    private const string SourceKindValue = "mediafoundation-video-capture";

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=672787
    // Hairs-Falsified-If: Any ActivateEntry or MediaFoundationPlatformScope is not disposed if CreateDescriptor throws.
    // Hairs-Human:        PENDING
    public static IReadOnlyList<InputDeviceDescriptor> EnumerateVideoDevices()
    {
        using MediaFoundationPlatformScope platform = new();
        List<ActivateEntry> activates = EnumerateActivates();

        try
        {
            List<InputDeviceDescriptor> descriptors = new(activates.Count);

            foreach (ActivateEntry entry in activates)
                descriptors.Add(CreateDescriptor(entry.Activate));

            return descriptors;
        }
        finally
        {
            foreach (ActivateEntry entry in activates)
                entry.Dispose();
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=81012A
    // Hairs-Falsified-If: mediaSourcePointer or activateObject leaks on partial activation failure, or the wrong device is activated.
    // Hairs-Human:        PENDING
    public static IMFMediaSource ActivateMediaSource(InputDeviceDescriptor descriptor,
        out object? activateObject, out object? mediaSourceObject)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        string? symbolicLink = GetNativeSymbolicLink(descriptor);
        InputCameraException? activationFailure = null;

        if (!string.IsNullOrWhiteSpace(symbolicLink) &&
            TryActivateMediaSourceFromSymbolicLink(symbolicLink, out IMFMediaSource? linkedMediaSource, out mediaSourceObject, out activationFailure) &&
            linkedMediaSource is not null)
        {
            activateObject = null;
            return linkedMediaSource;
        }

        List<ActivateEntry> activates = EnumerateActivates();

        activateObject = null;
        mediaSourceObject = null;

        try
        {
            foreach (ActivateEntry entry in activates)
            {
                string? entryLink = GetAllocatedString(entry.Activate, WindowsMediaFoundationNative.MF_DEVSOURCE_ATTRIBUTE_SOURCE_TYPE_VIDCAP_SYMBOLIC_LINK);
                bool matches = !string.IsNullOrWhiteSpace(symbolicLink)
                    ? StringComparer.Ordinal.Equals(symbolicLink, entryLink)
                    : descriptor.Id == CreateDescriptor(entry.Activate).Id;

                if (!matches)
                    continue;

                SetFrameServerShareMode(entry.Activate);

                Guid mediaSourceId = WindowsMediaFoundationNative.IMFMediaSourceId;
                int activationResult = entry.Activate.ActivateObject(ref mediaSourceId, out IntPtr mediaSourcePointer);

                if (activationResult < 0)
                {
                    activationFailure ??= WindowsCameraFaults.CreateException(activationResult, "Media Foundation camera activation failed.");
                    break;
                }

                IMFMediaSource mediaSource = WindowsComInterop.Wrap<IMFMediaSource>(mediaSourcePointer)
                    ?? throw WindowsCameraFaults.CreateException(unchecked((int)0x80004002), "Media Foundation camera source interface activation failed.");

                mediaSourceObject = mediaSource;

                activateObject = entry.ActivateObject;
                entry.Detach();

                return mediaSource;
            }
        }
        finally
        {
            foreach (ActivateEntry entry in activates)
                entry.Dispose();
        }

        if (activationFailure is not null)
            throw activationFailure;

        throw WindowsCameraFaults.CreateException(ComNative.E_NOTFOUND, "Selected camera was not found.");
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D4F5CE
    // Hairs-Human:        PENDING
    public static string? GetNativeSymbolicLink(InputDeviceDescriptor descriptor)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        return descriptor.Capabilities.FirstOrDefault(static capability => capability.Name == SymbolicLinkCapability).Value;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=3BBB05
    // Hairs-Falsified-If: Marshal.ReadIntPtr indexes past count, CoTaskMemFree is skipped, or individual IMFActivate pointers in activateArray leak on exception.
    // Hairs-Human:        PENDING
    private static List<ActivateEntry> EnumerateActivates()
    {
        WindowsCameraFaults.ThrowIfFailed(MediaFoundationPlatformNative.MFCreateAttributes(out IMFAttributes attributes, 1),
            "Media Foundation camera attribute store creation failed.");
        object? attributesObject = attributes;

        IntPtr activateArray = IntPtr.Zero;
        List<ActivateEntry> entries = [];

        try
        {
            Guid sourceType = WindowsMediaFoundationNative.MF_DEVSOURCE_ATTRIBUTE_SOURCE_TYPE;
            Guid videoCapture = WindowsMediaFoundationNative.MF_DEVSOURCE_ATTRIBUTE_SOURCE_TYPE_VIDCAP_GUID;
            WindowsCameraFaults.ThrowIfFailed(attributes.SetGUID(ref sourceType, ref videoCapture), "Media Foundation camera source filter failed.");
            WindowsCameraFaults.ThrowIfFailed(attributes.GetGUID(ref sourceType, out _), "Media Foundation camera source filter verification failed.");
            int enumerationResult = WindowsMediaFoundationNative.MFEnumDeviceSources(attributes, out activateArray, out uint count);

            if (enumerationResult == MediaFoundationPlatformNative.MF_E_NO_CAPTURE_DEVICES_AVAILABLE)
                return entries;

            WindowsCameraFaults.ThrowIfFailed(enumerationResult, "Media Foundation camera enumeration failed.");

            for (uint index = 0; index < count; index++)
            {
                IntPtr activatePointer = Marshal.ReadIntPtr(activateArray, checked((int)index * IntPtr.Size));

                if (WindowsComInterop.Wrap<IMFActivate>(activatePointer) is { } activate)
                    entries.Add(new ActivateEntry(activate));
            }

            return entries;
        }
        finally
        {
            if (activateArray != IntPtr.Zero)
                ComNative.CoTaskMemFree(activateArray);

            WindowsComInterop.Release(attributesObject);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=E7F047
    // Hairs-Falsified-If: The IMFAttributes COM object or partial IMFMediaSource leaks when MFCreateDeviceSource or attribute setup fails.
    // Hairs-Human:        PENDING
    private static bool TryActivateMediaSourceFromSymbolicLink(string symbolicLink, out IMFMediaSource? mediaSource,
        out object? mediaSourceObject, out InputCameraException? exception)
    {
        mediaSource = null;
        mediaSourceObject = null;
        exception = null;
        object? attributesObject = null;

        try
        {
            int result = MediaFoundationPlatformNative.MFCreateAttributes(out IMFAttributes attributes, 2);
            WindowsCameraFaults.ThrowIfFailed(result, "Media Foundation camera source attribute store creation failed.");

            attributesObject = attributes;

            Guid sourceType = WindowsMediaFoundationNative.MF_DEVSOURCE_ATTRIBUTE_SOURCE_TYPE;
            Guid videoCapture = WindowsMediaFoundationNative.MF_DEVSOURCE_ATTRIBUTE_SOURCE_TYPE_VIDCAP_GUID;

            result = attributes.SetGUID(ref sourceType, ref videoCapture);
            WindowsCameraFaults.ThrowIfFailed(result, "Media Foundation camera source type selection failed.");

            Guid symbolicLinkKey = WindowsMediaFoundationNative.MF_DEVSOURCE_ATTRIBUTE_SOURCE_TYPE_VIDCAP_SYMBOLIC_LINK;

            result = attributes.SetString(ref symbolicLinkKey, symbolicLink);
            WindowsCameraFaults.ThrowIfFailed(result, "Media Foundation camera symbolic link selection failed.");

            SetFrameServerShareMode(attributes);
            result = WindowsMediaFoundationNative.MFCreateDeviceSource(attributes, out IMFMediaSource linkedMediaSource);

            if (result < 0)
            {
                exception = WindowsCameraFaults.CreateException(result, "Media Foundation camera device source creation failed.");
                return false;
            }

            mediaSource = linkedMediaSource;
            mediaSourceObject = linkedMediaSource;

            return true;
        }
        catch (InputCameraException caughtException)
        {
            exception = caughtException;
            return false;
        }
        finally
        {
            WindowsComInterop.Release(attributesObject);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=4C6433
    // Hairs-Falsified-If: SetUINT32 is called with an invalid GUID or fails to surface an HRESULT error.
    // Hairs-Human:        PENDING
    private static void SetFrameServerShareMode(IMFAttributes attributes)
    {
        Guid frameServerShareMode = WindowsMediaFoundationNative.MF_DEVSOURCE_ATTRIBUTE_FRAMESERVER_SHARE_MODE;
        int result = attributes.SetUINT32(ref frameServerShareMode, 1);

        WindowsCameraFaults.ThrowIfFailed(result, "Media Foundation camera frame-server share mode selection failed.");
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=5ED061
    // Hairs-Human:        PENDING
    private static InputDeviceDescriptor CreateDescriptor(IMFActivate activate)
    {
        string? friendlyName = GetAllocatedString(activate, WindowsMediaFoundationNative.MF_DEVSOURCE_ATTRIBUTE_FRIENDLY_NAME);
        string? symbolicLink = GetAllocatedString(activate, WindowsMediaFoundationNative.MF_DEVSOURCE_ATTRIBUTE_SOURCE_TYPE_VIDCAP_SYMBOLIC_LINK);
        string stableSeed = string.IsNullOrWhiteSpace(symbolicLink) ? friendlyName ?? "unknown-camera" : symbolicLink;

        List<InputCapability> capabilities = [new(SourceKindCapability, SourceKindValue)];

        if (!string.IsNullOrWhiteSpace(symbolicLink))
            capabilities.Add(new InputCapability(SymbolicLinkCapability, symbolicLink));

        return new InputDeviceDescriptor(InputDeviceId.FromOpaqueValue(ToStableInputId(stableSeed)),
            InputKind.Camera, friendlyName ?? stableSeed, InputDeviceAvailability.Available, capabilities);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=8EB565
    // Hairs-Falsified-If: Unmanaged CoTaskMem string pointer leaks on exception or PtrToStringUni reads an invalid or non-null-terminated pointer.
    // Hairs-Human:        PENDING
    private static string? GetAllocatedString(IMFAttributes attributes, Guid key)
    {
        IntPtr value = IntPtr.Zero;
        
        try
        {
            int result = attributes.GetAllocatedString(ref key, out value, out _);
            if (result < 0 || value == IntPtr.Zero)
                return null;

            return Marshal.PtrToStringUni(value);
        }
        finally
        {
            if (value != IntPtr.Zero)
                ComNative.CoTaskMemFree(value);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=B8223B
    // Hairs-Human:        PENDING
    private static string ToStableInputId(string seed)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(seed));
        string suffix = Convert.ToHexString(hash, 0, 12).ToLowerInvariant();

        return $"windows:mediafoundation:camera:{suffix}";
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=5BA7DC
    // Hairs-Falsified-If: Dispose is skipped or called after Detach, or ShutdownObject/Release order leaks the COM IMFActivate.
    // Hairs-Human:        PENDING
    private sealed class ActivateEntry(IMFActivate activate) : IDisposable
    {
        private bool _detached;

        // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=4C2D14
        // Hairs-Human:        PENDING
        public object ActivateObject => Activate;

        public IMFActivate Activate { get; } = activate;

        // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=F33189
        // Hairs-Human:        PENDING
        public void Detach() => _detached = true;

        // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=445925
        // Hairs-Falsified-If: ShutdownObject throws before WindowsComInterop.Release runs, leaking the IMFActivate COM reference, or double-Dispose releases an already-released RCW.
        // Hairs-Human:        PENDING
        public void Dispose()
        {
            if (!_detached)
            {
                Activate.ShutdownObject();
                WindowsComInterop.Release(ActivateObject);
            }
        }
    }
}
