// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           3
// Human-reviewed:   0/3
// IP risk:          None
// Security risk:    None
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Input.Windows;

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=93CB31
// Hairs-Human:        PENDING
public readonly record struct WindowsRawInputReport
{
    // Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=A6847D
    // Hairs-Human:        PENDING
    public WindowsRawInputReport(WindowsRawMouseReport mouse)
    {
        Kind = WindowsRawInputDeviceKind.Mouse;
        Mouse = mouse;
        Keyboard = null;
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=E9D205
    // Hairs-Human:        PENDING
    public WindowsRawInputReport(WindowsRawKeyboardReport keyboard)
    {
        Kind = WindowsRawInputDeviceKind.Keyboard;
        Mouse = null;
        Keyboard = keyboard;
    }

    public WindowsRawInputDeviceKind Kind { get; }

    public WindowsRawMouseReport? Mouse { get; }

    public WindowsRawKeyboardReport? Keyboard { get; }
}
