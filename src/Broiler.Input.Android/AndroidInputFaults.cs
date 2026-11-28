// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   7
// Annotated:        7/7
// Exempt:           0
// Human-reviewed:   0/7
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       7
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Android;

/// <summary>
/// Builds the <see cref="InputFault"/> values the Android providers report.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6241E5
// Hairs-Human:        PENDING
public static class AndroidInputFaults
{
    /// <summary>The device id is not one this provider knows about.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B2224B
    // Hairs-Human:        PENDING
    public static InputFault DeviceNotFound(InputDeviceId id) =>
        new(InputErrorCategory.DeviceNotFound, "No Android input device is registered for '" + id.Value + "'.");

    /// <summary>The device was unplugged, or the Activity lost the input it was reading.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A7C868
    // Hairs-Human:        PENDING
    public static InputFault DeviceRemoved(InputDeviceId id) =>
        new(InputErrorCategory.DeviceRemoved, "The Android input device '" + id.Value + "' was removed.");

    /// <summary>
    /// The window lost focus, the Activity was paused, or the gesture was taken over by a parent
    /// view. Contacts in flight are cancelled rather than left pressed.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D55EAF
    // Hairs-Human:        PENDING
    public static InputFault CaptureLost(string reason) =>
        new(InputErrorCategory.CaptureDiscontinuity, "Android input capture was lost: " + reason + ".");

    /// <summary>The host has not attached a view, so no events can arrive.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=04FF9D
    // Hairs-Human:        PENDING
    public static InputFault HostUnavailable() =>
        new(InputErrorCategory.HostUnavailable, "No Android view is attached to deliver input events.");

    /// <summary>A capability the caller asked for is not offered by this device.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=0CCA2A
    // Hairs-Human:        PENDING
    public static InputFault UnsupportedCapability(string capability) =>
        new(InputErrorCategory.UnsupportedCapability, "The Android input device does not support " + capability + ".");

    /// <summary>An Android API call failed.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=95F4F9
    // Hairs-Human:        PENDING
    public static InputFault NativeFailure(string operation, Exception? exception = null) =>
        new(InputErrorCategory.NativeFailure, "The Android input operation '" + operation + "' failed.", exception);
}
