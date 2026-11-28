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

namespace Broiler.Input;

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=2763FE
// Hairs-Human:        PENDING
public interface IInputDeviceWatcher
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=6583A9
    // Hairs-Human:        PENDING
    event Action<InputDeviceChange>? DeviceChanged;
}
