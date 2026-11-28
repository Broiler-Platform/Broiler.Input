// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           1
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input;

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=A13EEF
// Hairs-Human:        PENDING
public readonly record struct InputDeviceId
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=552855
    // Hairs-Human:        PENDING
    public InputDeviceId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Input device IDs must be non-empty opaque values.", nameof(value));

        Value = value;
    }

    public string Value { get; }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=6773DF
    // Hairs-Human:        PENDING
    public static InputDeviceId FromOpaqueValue(string value) => new(value);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=A2ADC2
    // Hairs-Human:        PENDING
    public override string ToString() => Value;
}
