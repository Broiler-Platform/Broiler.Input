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
// Resource impact:  2/10 max
// Unverified:       12
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Keyboard;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; CS=9; CL=2; Fingerprint=B123BF
// Hairs-Human:        PENDING
public abstract class KeyboardInputDevice : InputDevice
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=01E5A4
    // Hairs-Human:        PENDING
    protected KeyboardInputDevice(InputDeviceDescriptor descriptor, IInputClock? clock = null) : base(descriptor, clock)
    {
        if (descriptor.Kind != InputKind.Keyboard)
            throw new ArgumentException("Keyboard devices require a keyboard descriptor.", nameof(descriptor));
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=F5634F
    // Hairs-Human:        PENDING
    public event Action<KeyboardKeyEvent>? KeyChanged;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=9C8B5F
    // Hairs-Human:        PENDING
    public event Action<KeyboardTextEvent>? TextInput;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=C1ECB4
    // Hairs-Human:        PENDING
    public event Action<KeyboardDeadKeyEvent>? DeadKeyInput;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=63D8E3
    // Hairs-Human:        PENDING
    public event Action<KeyboardCompositionEvent>? CompositionChanged;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=6CBB33
    // Hairs-Human:        PENDING
    public event Action<KeyboardLayoutChangedEvent>? LayoutChanged;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=CF736D
    // Hairs-Human:        PENDING
    protected void RaiseKeyChanged(KeyboardKeyEvent inputEvent)
    {
        if (CanDeliverInput)
            KeyChanged?.Invoke(inputEvent);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=1F67B5
    // Hairs-Human:        PENDING
    protected void RaiseTextInput(KeyboardTextEvent inputEvent)
    {
        if (CanDeliverInput)
            TextInput?.Invoke(inputEvent);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=DFA770
    // Hairs-Human:        PENDING
    protected void RaiseDeadKeyInput(KeyboardDeadKeyEvent inputEvent)
    {
        if (CanDeliverInput)
            DeadKeyInput?.Invoke(inputEvent);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=C024E6
    // Hairs-Human:        PENDING
    protected void RaiseCompositionChanged(KeyboardCompositionEvent inputEvent)
    {
        if (CanDeliverInput)
            CompositionChanged?.Invoke(inputEvent);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=F8E885
    // Hairs-Human:        PENDING
    protected void RaiseLayoutChanged(KeyboardLayoutChangedEvent inputEvent)
    {
        if (CanDeliverInput)
            LayoutChanged?.Invoke(inputEvent);
    }
}
