// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           7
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

namespace Broiler.Input;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=895D49
// Hairs-Human:        PENDING
public sealed class InputDiagnosticEvent
{
    private readonly IReadOnlyDictionary<string, string> _properties;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=BD6151
    // Hairs-Human:        PENDING
    public InputDiagnosticEvent(InputDiagnosticLevel level, string name, InputTimestamp timestamp,
        InputDeviceId? deviceId = null, InputErrorCategory? errorCategory = null, 
        IReadOnlyDictionary<string, string>? properties = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Diagnostic event names must be non-empty.", nameof(name));

        Level = level;
        Name = name;
        Timestamp = timestamp;
        DeviceId = deviceId;
        ErrorCategory = errorCategory;
        _properties = properties ?? new Dictionary<string, string>();
    }

    public InputDiagnosticLevel Level { get; }

    public string Name { get; }

    public InputTimestamp Timestamp { get; }

    public InputDeviceId? DeviceId { get; }

    public InputErrorCategory? ErrorCategory { get; }

    public IReadOnlyDictionary<string, string> Properties => _properties;
}
