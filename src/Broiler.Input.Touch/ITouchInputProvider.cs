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
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       1
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Input.Touch;

/// <summary>
/// Discovers and opens touch devices, mirroring
/// <c>Broiler.Input.Keyboard.IKeyboardInputProvider</c>.
/// </summary>
// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=303807
// Hairs-Human:        PENDING
public interface ITouchInputProvider : IInputProvider<TouchInputDevice, TouchOpenOptions> { }
