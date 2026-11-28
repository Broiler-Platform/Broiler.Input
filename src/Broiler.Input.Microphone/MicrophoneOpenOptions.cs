// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           4
// Human-reviewed:   0/3
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Microphone;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=9F0591
// Hairs-Human:        PENDING
public sealed record MicrophoneOpenOptions
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=4708CB
    // Hairs-Human:        PENDING
    public MicrophoneOpenOptions(MicrophoneFormat? preferredFormat = null, MicrophoneSessionOptions? sessionOptions = null, 
        MicrophoneEndpointRole role = MicrophoneEndpointRole.Console)
    {
        PreferredFormat = preferredFormat;
        SessionOptions = sessionOptions ?? MicrophoneSessionOptions.Default;
        Role = role;
    }

    public MicrophoneFormat? PreferredFormat { get; }

    public MicrophoneSessionOptions SessionOptions { get; }

    public MicrophoneEndpointRole Role { get; }

    public static MicrophoneOpenOptions Default { get; } = new();

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=61D712
    // Hairs-Human:        PENDING
    public static MicrophoneOpenOptions WithPreferredFormat(MicrophoneFormat format)
    {
        ArgumentNullException.ThrowIfNull(format);
        return new MicrophoneOpenOptions(format);
    }
}
