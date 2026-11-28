// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   6
// Annotated:        6/6
// Exempt:           0
// Human-reviewed:   0/6
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       6
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.Native.Windows;
using Broiler.Native.Windows.Wasapi;

namespace Broiler.Input.Microphone.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E9C738
// Hairs-Human:        PENDING
internal static class WindowsMicrophoneFaults
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=7851E6
    // Hairs-Human:        PENDING
    public static InputMicrophoneException CreateException(int hresult, string message) => new(CreateFault(hresult, message));

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=512E50
    // Hairs-Human:        PENDING
    public static InputFault CreateFault(int hresult, string message)
    {
        InputErrorCategory category = hresult switch
        {
            ComNative.E_ACCESSDENIED => InputErrorCategory.PermissionDenied,
            WindowsWasapiNative.AUDCLNT_E_DEVICE_IN_USE => InputErrorCategory.DeviceBusy,
            WindowsWasapiNative.AUDCLNT_E_UNSUPPORTED_FORMAT => InputErrorCategory.UnsupportedCapability,
            WindowsWasapiNative.AUDCLNT_E_DEVICE_INVALIDATED => InputErrorCategory.DeviceRemoved,
            ComNative.E_NOTFOUND => InputErrorCategory.DeviceNotFound,
            WindowsWasapiNative.AUDCLNT_E_SERVICE_NOT_RUNNING => InputErrorCategory.HostUnavailable,
            _ => InputErrorCategory.NativeFailure,
        };

        return new InputFault(category, FormatNativeFailureMessage(message, hresult), nativeErrorCode: hresult, nativeFacility: "WASAPI");
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7B06FA
    // Hairs-Human:        PENDING
    public static void ThrowIfFailed(int hresult, string message)
    {
        if (hresult < 0)
            throw CreateException(hresult, message);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=B0E402
    // Hairs-Human:        PENDING
    private static string FormatNativeFailureMessage(string message, int hresult)
    {
        string formattedCode = "0x" + unchecked((uint)hresult).ToString("X8");
        string? name = GetNativeErrorName(hresult);
        string suffix = name is null
            ? "WASAPI HRESULT " + formattedCode
            : "WASAPI HRESULT " + formattedCode + " (" + name + ")";

        return message + " Native error: " + suffix + ".";
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E87710
    // Hairs-Human:        PENDING
    private static string? GetNativeErrorName(int hresult) => hresult switch
    {
        ComNative.E_ACCESSDENIED => "E_ACCESSDENIED",
        ComNative.E_NOINTERFACE => "E_NOINTERFACE",
        ComNative.E_NOTFOUND => "E_NOTFOUND",
        ComNative.RPC_E_CHANGED_MODE => "RPC_E_CHANGED_MODE",
        WindowsWasapiNative.AUDCLNT_E_DEVICE_INVALIDATED => "AUDCLNT_E_DEVICE_INVALIDATED",
        WindowsWasapiNative.AUDCLNT_E_UNSUPPORTED_FORMAT => "AUDCLNT_E_UNSUPPORTED_FORMAT",
        WindowsWasapiNative.AUDCLNT_E_DEVICE_IN_USE => "AUDCLNT_E_DEVICE_IN_USE",
        WindowsWasapiNative.AUDCLNT_E_SERVICE_NOT_RUNNING => "AUDCLNT_E_SERVICE_NOT_RUNNING",
        _ => null,
    };
}
