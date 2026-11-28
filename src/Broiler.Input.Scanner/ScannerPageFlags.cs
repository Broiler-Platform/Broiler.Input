// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   0
// Annotated:        0/0
// Exempt:           7
// Human-reviewed:   0/0
// IP risk:          not assessed
// Security risk:    not assessed
// Criteria:         0/0
// Resource impact:  not assessed
// Unverified:       0
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Scanner;

[Flags]
public enum ScannerPageFlags
{
    None = 0,
    Preview = 1 << 0,
    DuplexBackSide = 1 << 1,
    EndOfBatch = 1 << 2,
    FormatChanged = 1 << 3,
    TimestampError = 1 << 4,
}
