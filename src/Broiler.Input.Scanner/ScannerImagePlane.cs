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

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=5AD7C3
// Hairs-Human:        PENDING
public readonly record struct ScannerImagePlane
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=89EB80
    // Hairs-Human:        PENDING
    public ScannerImagePlane(int offset, int length, int stride, int width, int height)
    {
        if (offset < 0)
            throw new ArgumentOutOfRangeException(nameof(offset), "Plane offset must not be negative.");

        if (length < 0)
            throw new ArgumentOutOfRangeException(nameof(length), "Plane length must not be negative.");

        Offset = offset;
        Length = length;
        Stride = stride;
        Width = width;
        Height = height;
    }

    public int Offset { get; }

    public int Length { get; }

    public int Stride { get; }

    public int Width { get; }

    public int Height { get; }
}
