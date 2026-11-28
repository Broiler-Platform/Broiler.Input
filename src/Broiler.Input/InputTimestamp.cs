// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           0
// Human-reviewed:   0/3
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input;

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; CS=9; CL=2; Fingerprint=ECBAF8
// Hairs-Human:        PENDING
public readonly record struct InputTimestamp(long Ticks, long Frequency, string ClockName)
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=881C52
    // Hairs-Human:        PENDING
    public bool IsValid => Frequency > 0;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=AB8AF2
    // Hairs-Human:        PENDING
    public TimeSpan ToElapsedTime() => Frequency <= 0 ? TimeSpan.Zero : TimeSpan.FromSeconds((double)Ticks / Frequency);
}
