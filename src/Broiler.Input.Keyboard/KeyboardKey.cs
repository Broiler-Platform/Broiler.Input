// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           2
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Keyboard;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=B7C691
// Hairs-Human:        PENDING
public readonly record struct KeyboardKey
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=AE8134
    // Hairs-Human:        PENDING
    public KeyboardKey(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Keyboard key names must be non-empty.", nameof(name));

        Name = name;
    }

    public string Name { get; }

    public static KeyboardKey Unknown { get; } = new("Unknown");

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=5E8F03
    // Hairs-Human:        PENDING
    public static KeyboardKey FromName(string name) => new(name);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=659C67
    // Hairs-Human:        PENDING
    public override string ToString() => Name;
}
