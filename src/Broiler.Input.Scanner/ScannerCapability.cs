// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           9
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

namespace Broiler.Input.Scanner;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=8; CL=3; Fingerprint=F7D0A6
// Hairs-Human:        PENDING
public sealed record ScannerCapability
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=8; CL=3; Fingerprint=7908B8
    // Hairs-Human:        PENDING
    public ScannerCapability(ScannerSourceKind source, int minDpi, int maxDpi, int stepDpi,
        int maxWidthMicrons, int maxHeightMicrons, IEnumerable<ScannerPixelFormat> supportedPixelFormats,
        bool supportsDuplex = false, bool isDefault = false)
    {
        if (minDpi <= 0)
            throw new ArgumentOutOfRangeException(nameof(minDpi), "Minimum scanner DPI must be positive.");

        if (maxDpi < minDpi)
            throw new ArgumentOutOfRangeException(nameof(maxDpi), "Maximum scanner DPI must be at least the minimum DPI.");

        if (stepDpi < 0)
            throw new ArgumentOutOfRangeException(nameof(stepDpi), "Scanner DPI step must not be negative.");

        if (maxWidthMicrons <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxWidthMicrons), "Maximum scan width must be positive.");

        if (maxHeightMicrons <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxHeightMicrons), "Maximum scan height must be positive.");

        ArgumentNullException.ThrowIfNull(supportedPixelFormats);

        Source = source;
        MinDpi = minDpi;
        MaxDpi = maxDpi;
        StepDpi = stepDpi;
        MaxWidthMicrons = maxWidthMicrons;
        MaxHeightMicrons = maxHeightMicrons;
        SupportedPixelFormats = supportedPixelFormats.ToArray();
        SupportsDuplex = supportsDuplex;
        IsDefault = isDefault;
    }

    public ScannerSourceKind Source { get; }

    public int MinDpi { get; }

    public int MaxDpi { get; }

    public int StepDpi { get; }

    public int MaxWidthMicrons { get; }

    public int MaxHeightMicrons { get; }

    public IReadOnlyList<ScannerPixelFormat> SupportedPixelFormats { get; }

    public bool SupportsDuplex { get; }

    public bool IsDefault { get; }
}
