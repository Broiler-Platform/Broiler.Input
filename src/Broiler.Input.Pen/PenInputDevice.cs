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

namespace Broiler.Input.Pen;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=23D92E
// Hairs-Human:        PENDING
public abstract class PenInputDevice : InputDevice
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=4EA6DD
    // Hairs-Human:        PENDING
    protected PenInputDevice(InputDeviceDescriptor descriptor, IInputClock? clock = null) : base(descriptor, clock)
    {
        if (descriptor.Kind != InputKind.Pen)
            throw new ArgumentException("Pen devices require a pen descriptor.", nameof(descriptor));
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=7E65FB
    // Hairs-Human:        PENDING
    public event Action<PenContactEvent>? ContactChanged;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=EC7656
    // Hairs-Human:        PENDING
    protected void RaiseContactChanged(PenContactEvent inputEvent)
    {
        if (CanDeliverInput)
            ContactChanged?.Invoke(inputEvent);
    }
}

