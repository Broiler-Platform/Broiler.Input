// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           2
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

namespace Broiler.Input.Touch.Android;

/// <summary>
/// Opens <see cref="AndroidTouchInputDevice"/> instances for touch devices the host has registered.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=0F756B
// Hairs-Human:        PENDING
public sealed class AndroidTouchProvider(AndroidCoordinateSpace? coordinateSpace = null, AndroidUptimeInputClock? clock = null) :
    AndroidInputProvider<TouchInputDevice, TouchOpenOptions>(clock), ITouchInputProvider
{
    private readonly AndroidCoordinateSpace _coordinateSpace = coordinateSpace ?? new AndroidCoordinateSpace();

    /// <summary>The display density used to convert event coordinates. Update it on configuration change.</summary>
    public AndroidCoordinateSpace CoordinateSpace => _coordinateSpace;

    /// <summary>
    /// Registers the built-in touch screen and returns its descriptor. A host that enumerates real
    /// Android device ids should call <see cref="AndroidInputProvider{TDevice,TOptions}.RegisterDevice"/>
    /// with an <see cref="AndroidInputDescriptors.Touch"/> descriptor instead.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=DD9905
    // Hairs-Human:        PENDING
    public InputDeviceDescriptor RegisterDefaultTouchScreen()
    {
        InputDeviceDescriptor descriptor = AndroidInputDescriptors.Touch();
        RegisterDevice(descriptor);
        return descriptor;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=18F4C1
    // Hairs-Human:        PENDING
    protected override TouchInputDevice CreateDevice(InputDeviceDescriptor descriptor, TouchOpenOptions options)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        return new AndroidTouchInputDevice(descriptor, _coordinateSpace, Clock, options);
    }
}
