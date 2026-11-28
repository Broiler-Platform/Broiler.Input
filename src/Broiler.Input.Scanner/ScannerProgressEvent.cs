// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           4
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

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=61B8FB
// Hairs-Human:        PENDING
public readonly record struct ScannerProgressEvent
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=4666CB
    // Hairs-Human:        PENDING
    public ScannerProgressEvent(InputEventHeader header, long pageNumber, double progressFraction, long bytesTransferred)
    {
        if (pageNumber < 0)
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must not be negative.");

        if (progressFraction is < 0.0 or > 1.0 || double.IsNaN(progressFraction))
            throw new ArgumentOutOfRangeException(nameof(progressFraction), "Progress fraction must be in [0.0, 1.0].");

        if (bytesTransferred < 0)
            throw new ArgumentOutOfRangeException(nameof(bytesTransferred), "Transferred byte count must not be negative.");

        Header = header;
        PageNumber = pageNumber;
        ProgressFraction = progressFraction;
        BytesTransferred = bytesTransferred;
    }

    public InputEventHeader Header { get; }

    public long PageNumber { get; }

    public double ProgressFraction { get; }

    public long BytesTransferred { get; }
}
