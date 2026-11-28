// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   0
// Annotated:        0/0
// Exempt:           13
// Human-reviewed:   0/0
// IP risk:          not assessed
// Security risk:    not assessed
// Criteria:         0/0
// Resource impact:  not assessed
// Unverified:       0
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Keyboard;

[Flags]
public enum KeyboardModifierState
{
    None = 0,
    Shift = 1,
    Control = 2,
    Alt = 4,
    LeftWindows = 8,
    RightWindows = 16,
    LeftShift = 32,
    RightShift = 64,
    LeftControl = 128,
    RightControl = 256,
    LeftAlt = 512,
    RightAlt = 1024,
}
