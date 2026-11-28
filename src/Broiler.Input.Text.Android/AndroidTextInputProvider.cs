// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           0
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  2/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using Broiler.Input.Android;

namespace Broiler.Input.Text.Android;

/// <summary>
/// Opens <see cref="AndroidTextInputDevice"/> instances for the Android input method.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=5BC9C9
// Hairs-Human:        PENDING
public sealed class AndroidTextInputProvider(AndroidUptimeInputClock? clock = null) :
    AndroidInputProvider<TextInputDevice, TextInputOpenOptions>(clock), ITextInputProvider
{

    /// <summary>
    /// The editor an input method queries. Assigning it after devices are open updates them, so a
    /// host can attach the editor when focus moves rather than when the device is created.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=EE50D5
    // Hairs-Human:        PENDING
    public IAndroidEditorTextSource? EditorTextSource
    {
        get;
        set
        {
            field = value;
            if (TryGetOpenDevice(AndroidInputDescriptors.Text().Id, out TextInputDevice? device) &&
                device is AndroidTextInputDevice androidDevice)
            {
                androidDevice.EditorTextSource = value;
            }
        }
    }

    /// <summary>Registers the input-method device and returns its descriptor.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=ACDB53
    // Hairs-Human:        PENDING
    public InputDeviceDescriptor RegisterInputMethod()
    {
        InputDeviceDescriptor descriptor = AndroidInputDescriptors.Text();
        RegisterDevice(descriptor);
        return descriptor;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; CS=7; CL=5; Fingerprint=A50244
    // Hairs-Human:        PENDING
    protected override TextInputDevice CreateDevice(InputDeviceDescriptor descriptor, TextInputOpenOptions options)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        return new AndroidTextInputDevice(descriptor, Clock, options, EditorTextSource);
    }
}
