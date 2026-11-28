// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           0
// Human-reviewed:   0/3
// IP risk:          None
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Input.Android;

/// <summary>
/// The lifecycle notifications an Android provider sends to a device it opened.
/// </summary>
/// <remarks>
/// <c>InputDevice.MarkUnavailable</c> and the fault helpers are protected, so a provider in a
/// different assembly cannot drive them directly. Each Android device implements this interface to
/// expose exactly the two transitions a provider needs, without widening the base class surface.
/// </remarks>
// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=B686D7
// Hairs-Human:        PENDING
public interface IAndroidInputDevice
{
    /// <summary>
    /// The backing Android device is gone. The device marks itself unavailable and records the
    /// fault.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=EBBD3B
    // Hairs-Human:        PENDING
    void NotifyRemoved(InputFault fault);

    /// <summary>
    /// Input capture ended while the device was running — the Activity paused, the window lost
    /// focus, or a parent view intercepted the gesture. Anything in flight is cancelled.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=56D18F
    // Hairs-Human:        PENDING
    void NotifyCaptureLost(string reason);
}
