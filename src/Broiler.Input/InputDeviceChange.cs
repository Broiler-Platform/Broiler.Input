// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   1
// Annotated:        1/1
// Exempt:           3
// Human-reviewed:   0/1
// IP risk:          None
// Security risk:    None
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       1
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Input;

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; CS=9; CL=2; Fingerprint=C2BAFC
// Hairs-Human:        PENDING
public sealed class InputDeviceChange(InputDeviceChangeKind kind, InputDeviceDescriptor descriptor, InputTimestamp timestamp)
{
    public InputDeviceChangeKind Kind { get; } = kind;

    public InputDeviceDescriptor Descriptor { get; } = descriptor;

    public InputTimestamp Timestamp { get; } = timestamp;
}
