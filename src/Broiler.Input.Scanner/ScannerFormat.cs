// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           5
// Human-reviewed:   0/2
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       2
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Scanner;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=7F4CD5
// Hairs-Human:        PENDING
public sealed record ScannerFormat
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=F4C44F
    // Hairs-Human:        PENDING
    public ScannerFormat(ScannerSourceKind source, int dpiX, int dpiY, ScannerPixelFormat pixelFormat,
        ScannerRegion? region = null)
    {
        if (dpiX <= 0)
            throw new ArgumentOutOfRangeException(nameof(dpiX), "Scanner horizontal DPI must be positive.");

        if (dpiY <= 0)
            throw new ArgumentOutOfRangeException(nameof(dpiY), "Scanner vertical DPI must be positive.");

        Source = source;
        DpiX = dpiX;
        DpiY = dpiY;
        PixelFormat = pixelFormat;
        Region = region;
    }

    public ScannerSourceKind Source { get; }

    public int DpiX { get; }

    public int DpiY { get; }

    public ScannerPixelFormat PixelFormat { get; }

    public ScannerRegion? Region { get; }
}
