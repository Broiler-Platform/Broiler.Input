// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   1
// Annotated:        1/1
// Exempt:           0
// Human-reviewed:   0/1
// IP risk:          None
// Security risk:    None
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       1
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.Input.Windows;

namespace Broiler.Input.Mouse.Windows;

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=2FBC74
// Hairs-Human:        PENDING
public readonly record struct WindowsRawMouseBufferedEvent(WindowsRawInputDeviceIdentity Device, InputTimestamp Timestamp, 
    int DeltaX, int DeltaY, ushort ButtonFlags, ushort ButtonData, bool IsAbsolute);
