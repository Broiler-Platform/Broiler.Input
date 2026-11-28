// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   0
// Annotated:        0/0
// Exempt:           6
// Human-reviewed:   0/0
// IP risk:          not assessed
// Security risk:    not assessed
// Criteria:         0/0
// Resource impact:  not assessed
// Unverified:       0
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Camera;

[Flags]
public enum CameraFrameFlags
{
    None = 0,
    Discontinuous = 1 << 0,
    FormatChanged = 1 << 1,
    EndOfStream = 1 << 2,
    TimestampError = 1 << 3,
}
