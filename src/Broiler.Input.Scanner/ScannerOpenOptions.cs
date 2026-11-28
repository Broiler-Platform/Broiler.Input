// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           3
// Human-reviewed:   0/3
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Scanner;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=0A41E0
// Hairs-Human:        PENDING
public sealed record ScannerOpenOptions
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=E94CCF
    // Hairs-Human:        PENDING
    public ScannerOpenOptions(ScannerFormat? preferredFormat = null, ScannerSessionOptions? sessionOptions = null)
    {
        PreferredFormat = preferredFormat;
        SessionOptions = sessionOptions ?? ScannerSessionOptions.BatchDefault;
    }

    public ScannerFormat? PreferredFormat { get; }

    public ScannerSessionOptions SessionOptions { get; }

    public static ScannerOpenOptions Default { get; } = new();

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=C007D2
    // Hairs-Human:        PENDING
    public static ScannerOpenOptions WithPreferredFormat(ScannerFormat format)
    {
        ArgumentNullException.ThrowIfNull(format);
        return new ScannerOpenOptions(format);
    }
}
