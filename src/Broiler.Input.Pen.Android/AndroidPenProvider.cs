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

namespace Broiler.Input.Pen.Android;

/// <summary>
/// Opens <see cref="AndroidPenInputDevice"/> instances for stylus devices the host has registered.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=E198DE
// Hairs-Human:        PENDING
public sealed class AndroidPenProvider(AndroidCoordinateSpace? coordinateSpace = null, AndroidUptimeInputClock? clock = null) :
    AndroidInputProvider<PenInputDevice, PenOpenOptions>(clock), IPenInputProvider
{
    private readonly AndroidCoordinateSpace _coordinateSpace = coordinateSpace ?? new AndroidCoordinateSpace();

    /// <summary>The display density used to convert event coordinates.</summary>
    public AndroidCoordinateSpace CoordinateSpace => _coordinateSpace;

    /// <summary>
    /// Registers a stylus and returns its descriptor. Hosts that enumerate real Android device ids
    /// should register an <see cref="AndroidInputDescriptors.Pen"/> descriptor with the reported
    /// capabilities instead of relying on this default.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=962BF5
    // Hairs-Human:        PENDING
    public InputDeviceDescriptor RegisterDefaultStylus(bool supportsTilt = false, bool supportsEraser = false)
    {
        InputDeviceDescriptor descriptor = AndroidInputDescriptors.Pen(supportsTilt: supportsTilt, supportsEraser: supportsEraser);
        RegisterDevice(descriptor);
        return descriptor;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=D47415
    // Hairs-Human:        PENDING
    protected override PenInputDevice CreateDevice(InputDeviceDescriptor descriptor, PenOpenOptions options)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        return new AndroidPenInputDevice(descriptor, _coordinateSpace, Clock, options);
    }
}
