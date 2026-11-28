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
// Resource impact:  1/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Touch;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=483729
// Hairs-Human:        PENDING
public abstract class TouchInputDevice : InputDevice
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=DA9AC1
    // Hairs-Human:        PENDING
    protected TouchInputDevice(InputDeviceDescriptor descriptor, IInputClock? clock = null) : base(descriptor, clock)
    {
        if (descriptor.Kind != InputKind.Touch)
            throw new ArgumentException("Touch devices require a touch descriptor.", nameof(descriptor));
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=4F8027
    // Hairs-Human:        PENDING
    public event Action<TouchContactEvent>? ContactChanged;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=7E0BCB
    // Hairs-Human:        PENDING
    protected void RaiseContactChanged(TouchContactEvent inputEvent)
    {
        if (CanDeliverInput)
            ContactChanged?.Invoke(inputEvent);
    }
}

