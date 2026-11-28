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

namespace Broiler.Input.Keyboard;

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; CS=9; CL=2; Fingerprint=B3B766
// Hairs-Human:        PENDING
public readonly record struct KeyboardLayoutChangedEvent(InputEventHeader Header, nint NativeKeyboardLayout, 
    int CharacterSet, string? LayoutName = null, InputEventSource Source = InputEventSource.Semantic);
