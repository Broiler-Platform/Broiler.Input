// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           6
// Human-reviewed:   0/2
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       2
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Linq;

namespace Broiler.Input;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=D77199
// Hairs-Human:        PENDING
public sealed class InputDeviceDescriptor
{
    private readonly InputCapability[] _capabilities;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=EA8842
    // Hairs-Human:        PENDING
    public InputDeviceDescriptor(InputDeviceId id,InputKind kind,string displayName,
        InputDeviceAvailability availability = InputDeviceAvailability.Available,
        IEnumerable<InputCapability>? capabilities = null)
    {
        if (kind == InputKind.Unknown)
            throw new ArgumentException("Device descriptors must name a concrete input kind.", nameof(kind));

        Id = id;
        Kind = kind;
        DisplayName = string.IsNullOrWhiteSpace(displayName) ? id.Value : displayName;
        Availability = availability;
        _capabilities = capabilities?.ToArray() ?? [];
    }

    public InputDeviceId Id { get; }

    public InputKind Kind { get; }

    public string DisplayName { get; }

    public InputDeviceAvailability Availability { get; }

    public IReadOnlyList<InputCapability> Capabilities => _capabilities;
}
