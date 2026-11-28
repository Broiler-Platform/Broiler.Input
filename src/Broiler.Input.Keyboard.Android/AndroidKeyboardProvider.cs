// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           0
// Human-reviewed:   0/3
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using Broiler.Input.Android;

namespace Broiler.Input.Keyboard.Android;

/// <summary>
/// Opens <see cref="AndroidKeyboardInputDevice"/> instances for keyboards the host has registered.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=8CE9E7
// Hairs-Human:        PENDING
public sealed class AndroidKeyboardProvider(AndroidUptimeInputClock? clock = null) :
    AndroidInputProvider<KeyboardInputDevice, KeyboardOpenOptions>(clock), IKeyboardInputProvider
{

    /// <summary>
    /// Registers the logical keyboard that carries virtual keys from the soft keyboard and any
    /// unattributed key event. A host that tracks physical keyboards through
    /// <c>InputManager.InputDeviceListener</c> registers those separately so hot-plug is visible.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=B55AA7
    // Hairs-Human:        PENDING
    public InputDeviceDescriptor RegisterDefaultKeyboard()
    {
        InputDeviceDescriptor descriptor = AndroidInputDescriptors.Keyboard();
        RegisterDevice(descriptor);
        
        return descriptor;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=5AEF1C
    // Hairs-Human:        PENDING
    protected override KeyboardInputDevice CreateDevice(InputDeviceDescriptor descriptor, KeyboardOpenOptions options)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        return new AndroidKeyboardInputDevice(descriptor, Clock, options);
    }
}
