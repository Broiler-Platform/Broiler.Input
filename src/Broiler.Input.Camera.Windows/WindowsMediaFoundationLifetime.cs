// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   9
// Annotated:        9/9
// Exempt:           3
// Human-reviewed:   0/9
// IP risk:          Low
// Security risk:    High
// Criteria:         3/3
// Resource impact:  3/10 max
// Unverified:       9
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.Input.Windows;
using Broiler.Native.Windows;
using Broiler.Native.Windows.MediaFoundation;
using System;
using System.Runtime.Versioning;

namespace Broiler.Input.Camera.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=60BE6F
// Hairs-Falsified-If: MFStartup is not paired with MFShutdown and _comApartment.Dispose on Dispose or constructor failure, leaking Media Foundation or COM initialization counts.
// Hairs-Human:        PENDING
[SupportedOSPlatform("windows")]
internal sealed class MediaFoundationPlatformScope : IDisposable
{
    private readonly WindowsComApartmentScope _comApartment;
    private bool _mediaFoundationStarted;
    private bool _disposed;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=879C85
    // Hairs-Falsified-If: MFStartup fails and _comApartment.Dispose is skipped in rollback or incorrect MF_VERSION/MFSTARTUP_NOSOCKET flags corrupt platform initialization.
    // Hairs-Human:        PENDING
    public MediaFoundationPlatformScope()
    {
        _comApartment = WindowsComApartmentScope.Enter(
            static hresult => WindowsCameraFaults.CreateException(hresult, "COM initialization failed.", "COM"));

        try
        {
            int result = MediaFoundationPlatformNative.MFStartup(MediaFoundationPlatformNative.MF_VERSION,
                MediaFoundationPlatformNative.MFSTARTUP_NOSOCKET);

            WindowsCameraFaults.ThrowIfFailed(result, "Media Foundation startup failed.");
            _mediaFoundationStarted = true;
        }
        catch
        {
            _comApartment.Dispose();
            throw;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=070A74
    // Hairs-Falsified-If: Concurrent Dispose calls race on non-atomic _disposed causing double MFShutdown or _comApartment.Dispose, or an exception leaves _disposed false.
    // Hairs-Human:        PENDING
    public void Dispose()
    {
        if (_disposed)
            return;

        if (_mediaFoundationStarted)
            _ = MediaFoundationPlatformNative.MFShutdown();

        _comApartment.Dispose();
        _disposed = true;
    }
}

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2C5FCF
// Hairs-Human:        PENDING
internal static class WindowsCameraFaults
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=3CC663
    // Hairs-Human:        PENDING
    public static InputCameraException CreateException(int hresult, string message, string nativeFacility = "MediaFoundation") =>
        new(CreateFault(hresult, message, nativeFacility));

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=FEA158
    // Hairs-Human:        PENDING
    public static InputFault CreateFault(int hresult, string message, string nativeFacility = "MediaFoundation")
    {
        InputErrorCategory category = hresult switch
        {
            ComNative.E_ACCESSDENIED => InputErrorCategory.PermissionDenied,
            ComNative.E_NOTFOUND or
                MediaFoundationPlatformNative.MF_E_NOT_FOUND or
                MediaFoundationPlatformNative.MF_E_NO_CAPTURE_DEVICES_AVAILABLE or
                MediaFoundationPlatformNative.MF_E_CAPTURE_SOURCE_NO_VIDEO_STREAM_PRESENT => InputErrorCategory.DeviceNotFound,
            MediaFoundationPlatformNative.MF_E_VIDEO_DEVICE_LOCKED or
                MediaFoundationPlatformNative.MF_E_VIDEO_RECORDING_DEVICE_PREEMPTED => InputErrorCategory.DeviceBusy,
            MediaFoundationPlatformNative.MF_E_INVALIDMEDIATYPE => InputErrorCategory.UnsupportedCapability,
            MediaFoundationPlatformNative.MF_E_UNSUPPORTED_CAPTURE_DEVICE_PRESENT => InputErrorCategory.UnsupportedCapability,
            MediaFoundationPlatformNative.MF_E_SHUTDOWN or
                MediaFoundationPlatformNative.MF_E_VIDEO_RECORDING_DEVICE_INVALIDATED => InputErrorCategory.DeviceRemoved,
            MediaFoundationPlatformNative.MF_E_PLATFORM_NOT_INITIALIZED or
                MediaFoundationPlatformNative.MF_E_NOT_INITIALIZED or
                MediaFoundationPlatformNative.MF_E_NOT_AVAILABLE or
                MediaFoundationPlatformNative.MF_E_DISABLED_IN_SAFEMODE => InputErrorCategory.HostUnavailable,
            _ => InputErrorCategory.NativeFailure,
        };

        return new InputFault(category, FormatNativeFailureMessage(message, hresult, nativeFacility),
            nativeErrorCode: hresult, nativeFacility: nativeFacility);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7B06FA
    // Hairs-Human:        PENDING
    public static void ThrowIfFailed(int hresult, string message)
    {
        if (hresult < 0)
            throw CreateException(hresult, message);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=5198B7
    // Hairs-Human:        PENDING
    private static string FormatNativeFailureMessage(string message, int hresult, string nativeFacility)
    {
        string formattedCode = "0x" + unchecked((uint)hresult).ToString("X8");
        string? name = GetNativeErrorName(hresult);
        string suffix = name is null
            ? nativeFacility + " HRESULT " + formattedCode
            : nativeFacility + " HRESULT " + formattedCode + " (" + name + ")";

        return message + " Native error: " + suffix + ".";
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7AE596
    // Hairs-Human:        PENDING
    private static string? GetNativeErrorName(int hresult) => hresult switch
    {
        ComNative.E_ACCESSDENIED => "E_ACCESSDENIED",
        ComNative.E_NOTFOUND => "E_NOTFOUND",
        ComNative.RPC_E_CHANGED_MODE => "RPC_E_CHANGED_MODE",
        MediaFoundationPlatformNative.MF_E_PLATFORM_NOT_INITIALIZED => "MF_E_PLATFORM_NOT_INITIALIZED",
        MediaFoundationPlatformNative.MF_E_INVALIDMEDIATYPE => "MF_E_INVALIDMEDIATYPE",
        MediaFoundationPlatformNative.MF_E_NOT_INITIALIZED => "MF_E_NOT_INITIALIZED",
        MediaFoundationPlatformNative.MF_E_NO_MORE_TYPES => "MF_E_NO_MORE_TYPES",
        MediaFoundationPlatformNative.MF_E_NOT_FOUND => "MF_E_NOT_FOUND",
        MediaFoundationPlatformNative.MF_E_NOT_AVAILABLE => "MF_E_NOT_AVAILABLE",
        MediaFoundationPlatformNative.MF_E_ATTRIBUTENOTFOUND => "MF_E_ATTRIBUTENOTFOUND",
        MediaFoundationPlatformNative.MF_E_DISABLED_IN_SAFEMODE => "MF_E_DISABLED_IN_SAFEMODE",
        MediaFoundationPlatformNative.MF_E_SHUTDOWN => "MF_E_SHUTDOWN",
        MediaFoundationPlatformNative.MF_E_VIDEO_RECORDING_DEVICE_INVALIDATED => "MF_E_VIDEO_RECORDING_DEVICE_INVALIDATED",
        MediaFoundationPlatformNative.MF_E_VIDEO_RECORDING_DEVICE_PREEMPTED => "MF_E_VIDEO_RECORDING_DEVICE_PREEMPTED",
        MediaFoundationPlatformNative.MF_E_VIDEO_DEVICE_LOCKED => "MF_E_VIDEO_DEVICE_LOCKED",
        MediaFoundationPlatformNative.MF_E_NO_CAPTURE_DEVICES_AVAILABLE => "MF_E_NO_CAPTURE_DEVICES_AVAILABLE",
        MediaFoundationPlatformNative.MF_E_CAPTURE_SOURCE_NO_VIDEO_STREAM_PRESENT => "MF_E_CAPTURE_SOURCE_NO_VIDEO_STREAM_PRESENT",
        MediaFoundationPlatformNative.MF_E_UNSUPPORTED_CAPTURE_DEVICE_PRESENT => "MF_E_UNSUPPORTED_CAPTURE_DEVICE_PRESENT",
        _ => null,
    };
}
