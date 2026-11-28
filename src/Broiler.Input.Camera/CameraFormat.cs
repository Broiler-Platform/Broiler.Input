// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           5
// Human-reviewed:   0/3
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Camera;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=8DD704
// Hairs-Human:        PENDING
public sealed record CameraFormat
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=6EF906
    // Hairs-Human:        PENDING
    public CameraFormat(int width, int height, int frameRateNumerator, int frameRateDenominator, CameraPixelFormat pixelFormat)
    {
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), "Camera width must be positive.");
        
        if (height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height), "Camera height must be positive.");
        
        if (frameRateNumerator < 0)
            throw new ArgumentOutOfRangeException(nameof(frameRateNumerator), "Frame rate numerator must not be negative.");
        
        if (frameRateDenominator <= 0)
            throw new ArgumentOutOfRangeException(nameof(frameRateDenominator), "Frame rate denominator must be positive.");

        Width = width;
        Height = height;
        FrameRateNumerator = frameRateNumerator;
        FrameRateDenominator = frameRateDenominator;
        PixelFormat = pixelFormat;
    }

    public int Width { get; }

    public int Height { get; }

    public int FrameRateNumerator { get; }

    public int FrameRateDenominator { get; }

    public CameraPixelFormat PixelFormat { get; }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=7E1E75
    // Hairs-Human:        PENDING
    public double FramesPerSecond => FrameRateDenominator == 0 ? 0 : (double)FrameRateNumerator / FrameRateDenominator;
}
