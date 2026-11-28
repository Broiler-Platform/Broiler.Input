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

using Broiler.Input.Keyboard;

namespace Broiler.Input.Legacy;

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=45F7BD
// Hairs-Human:        PENDING
public readonly record struct LegacyKeyEvent(int VirtualKey, bool Control, bool Shift, bool Alt, int ScanCode = 0, 
    KeyboardKeyLocation Location = KeyboardKeyLocation.Standard, bool IsSystemKey = false);
