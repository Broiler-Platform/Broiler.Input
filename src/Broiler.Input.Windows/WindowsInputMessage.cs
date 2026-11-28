// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           0
// Human-reviewed:   0/2
// IP risk:          None
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       2
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.Versioning;

namespace Broiler.Input.Windows;

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=EAF5C0
// Hairs-Human:        PENDING
[SupportedOSPlatform("windows")]
public readonly record struct WindowsInputMessage(IntPtr Hwnd, uint Message, IntPtr WParam, IntPtr LParam, InputTimestamp Timestamp)
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=2507D3
    // Hairs-Human:        PENDING
    public WindowsInputMessage(IntPtr hwnd, uint message, IntPtr wParam, IntPtr lParam)
        : this(hwnd, message, wParam, lParam, WindowsInputClock.Shared.GetTimestamp()) { }
}
