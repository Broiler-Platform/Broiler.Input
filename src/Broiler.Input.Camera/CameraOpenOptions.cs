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
// Resource impact:  1/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Camera;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=DD7601
// Hairs-Human:        PENDING
public sealed record CameraOpenOptions
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=77E0B5
    // Hairs-Human:        PENDING
    public CameraOpenOptions(CameraFormat? preferredFormat = null, CameraSessionOptions? sessionOptions = null)
    {
        PreferredFormat = preferredFormat;
        SessionOptions = sessionOptions ?? CameraSessionOptions.PreviewDefault;
    }

    public CameraFormat? PreferredFormat { get; }

    public CameraSessionOptions SessionOptions { get; }

    public static CameraOpenOptions Default { get; } = new();

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=050667
    // Hairs-Human:        PENDING
    public static CameraOpenOptions WithPreferredFormat(CameraFormat format)
    {
        ArgumentNullException.ThrowIfNull(format);
        return new CameraOpenOptions(format);
    }
}
