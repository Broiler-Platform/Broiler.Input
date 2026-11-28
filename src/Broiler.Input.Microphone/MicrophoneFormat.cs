// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           4
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Microphone;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=F47650
// Hairs-Human:        PENDING
public sealed record MicrophoneFormat
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=FDA6E2
    // Hairs-Human:        PENDING
    public MicrophoneFormat(int sampleRate, int channelCount, int bitsPerSample, MicrophoneSampleFormat sampleFormat)
    {
        if (sampleRate <= 0)
            throw new ArgumentOutOfRangeException(nameof(sampleRate), "Sample rate must be positive.");
        
        if (channelCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(channelCount), "Channel count must be positive.");
        
        if (bitsPerSample <= 0)
            throw new ArgumentOutOfRangeException(nameof(bitsPerSample), "Bits per sample must be positive.");

        SampleRate = sampleRate;
        ChannelCount = channelCount;
        BitsPerSample = bitsPerSample;
        SampleFormat = sampleFormat;
    }

    public int SampleRate { get; }

    public int ChannelCount { get; }

    public int BitsPerSample { get; }

    public MicrophoneSampleFormat SampleFormat { get; }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=35D62D
    // Hairs-Human:        PENDING
    public int BytesPerSample => checked((BitsPerSample + 7) / 8);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=339387
    // Hairs-Human:        PENDING
    public int BytesPerFrame => checked(BytesPerSample * ChannelCount);
}
