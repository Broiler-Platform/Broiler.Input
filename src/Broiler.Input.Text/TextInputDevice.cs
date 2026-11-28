// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   6
// Annotated:        6/6
// Exempt:           0
// Human-reviewed:   0/6
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       6
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Text;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=D02A46
// Hairs-Human:        PENDING
public abstract class TextInputDevice : InputDevice
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=4C3550
    // Hairs-Human:        PENDING
    protected TextInputDevice(InputDeviceDescriptor descriptor, IInputClock? clock = null) : base(descriptor, clock)
    {
        if (descriptor.Kind != InputKind.Keyboard)
            throw new ArgumentException("Text input devices currently use keyboard descriptors.", nameof(descriptor));
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=84515A
    // Hairs-Human:        PENDING
    public event Action<TextInputEvent>? TextInput;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=0BCDA0
    // Hairs-Human:        PENDING
    public event Action<TextCompositionEvent>? CompositionChanged;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=16614F
    // Hairs-Human:        PENDING
    protected void RaiseTextInput(TextInputEvent inputEvent)
    {
        if (CanDeliverInput)
            TextInput?.Invoke(inputEvent);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=4AAC9D
    // Hairs-Human:        PENDING
    protected void RaiseCompositionChanged(TextCompositionEvent inputEvent)
    {
        if (CanDeliverInput)
            CompositionChanged?.Invoke(inputEvent);
    }
}

