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

namespace Broiler.Input.Linux;

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=9B352E
// Hairs-Human:        PENDING
public sealed record LinuxEvdevDeviceInfo(LinuxEvdevDeviceKind Kind, string EventName, string EventPath, string DisplayName,
    InputDeviceDescriptor Descriptor, LinuxEvdevCapabilitySet Capabilities);
