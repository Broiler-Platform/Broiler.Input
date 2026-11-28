// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           3
// Human-reviewed:   0/2
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       2
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=DEF95E
// Hairs-Human:        PENDING
public sealed record InputDeliveryOptions
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=BDF16C
    // Hairs-Human:        PENDING
    public InputDeliveryOptions(int capacity, InputDeliveryOverflowPolicy overflowPolicy)
    {
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Delivery capacity must be positive.");

        Capacity = capacity;
        OverflowPolicy = overflowPolicy;
    }

    public int Capacity { get; }

    public InputDeliveryOverflowPolicy OverflowPolicy { get; }

    public static InputDeliveryOptions DiscreteDefault { get; } = new(64, InputDeliveryOverflowPolicy.DropOldest);
}
