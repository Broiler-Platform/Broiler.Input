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
// Resource impact:  1/10 max
// Unverified:       2
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Microphone;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=A4EAC4
// Hairs-Human:        PENDING
public sealed record MicrophoneSessionOptions
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=14744F
    // Hairs-Human:        PENDING
    public MicrophoneSessionOptions(InputDeliveryOptions? deliveryOptions = null, bool reportSilence = true, 
        bool reportDiscontinuities = true, TimeSpan? requestedLatency = null)
    {
        DeliveryOptions = deliveryOptions ?? new InputDeliveryOptions(8, InputDeliveryOverflowPolicy.DropOldest);
        ReportSilence = reportSilence;
        ReportDiscontinuities = reportDiscontinuities;
        RequestedLatency = requestedLatency ?? TimeSpan.FromMilliseconds(100);

        if (RequestedLatency < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(requestedLatency), "Requested latency must not be negative.");
    }

    public InputDeliveryOptions DeliveryOptions { get; }

    public bool ReportSilence { get; }

    public bool ReportDiscontinuities { get; }

    public TimeSpan RequestedLatency { get; }

    public static MicrophoneSessionOptions Default { get; } = new();
}
