// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   12
// Annotated:        12/12
// Exempt:           0
// Human-reviewed:   0/12
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       12
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Mouse;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=6C959E
// Hairs-Human:        PENDING
public abstract class MouseInputDevice : InputDevice
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=62EE4A
    // Hairs-Human:        PENDING
    protected MouseInputDevice(InputDeviceDescriptor descriptor, IInputClock? clock = null) : base(descriptor, clock)
    {
        if (descriptor.Kind != InputKind.Mouse)
            throw new ArgumentException("Mouse devices require a mouse descriptor.", nameof(descriptor));
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=9722E1
    // Hairs-Human:        PENDING
    public event Action<MouseMoveEvent>? Moved;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=E290D1
    // Hairs-Human:        PENDING
    public event Action<MouseButtonEvent>? ButtonChanged;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=4767C2
    // Hairs-Human:        PENDING
    public event Action<MouseWheelEvent>? WheelChanged;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=AF020D
    // Hairs-Human:        PENDING
    public event Action<MouseLeaveEvent>? Left;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=66D789
    // Hairs-Human:        PENDING
    public event Action<MouseCaptureLostEvent>? CaptureLost;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=47DCD7
    // Hairs-Human:        PENDING
    protected void RaiseMoved(MouseMoveEvent inputEvent)
    {
        if (CanDeliverInput)
            Moved?.Invoke(inputEvent);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=301A5B
    // Hairs-Human:        PENDING
    protected void RaiseButtonChanged(MouseButtonEvent inputEvent)
    {
        if (CanDeliverInput)
            ButtonChanged?.Invoke(inputEvent);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=C351C8
    // Hairs-Human:        PENDING
    protected void RaiseWheelChanged(MouseWheelEvent inputEvent)
    {
        if (CanDeliverInput)
            WheelChanged?.Invoke(inputEvent);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=0474E9
    // Hairs-Human:        PENDING
    protected void RaiseLeft(MouseLeaveEvent inputEvent)
    {
        if (CanDeliverInput)
            Left?.Invoke(inputEvent);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=192617
    // Hairs-Human:        PENDING
    protected void RaiseCaptureLost(MouseCaptureLostEvent inputEvent)
    {
        if (CanDeliverInput)
            CaptureLost?.Invoke(inputEvent);
    }
}
