// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           6
// Human-reviewed:   0/2
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       2
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Input.Camera;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=D26827
// Hairs-Human:        PENDING
public sealed record CameraSessionOptions
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=60D1BC
    // Hairs-Human:        PENDING
    public CameraSessionOptions(InputDeliveryOptions? deliveryOptions = null,
        CameraFrameDeliveryMode deliveryMode = CameraFrameDeliveryMode.LatestFramePreview,
        bool reportFormatChanges = true, bool reportDiscontinuities = true)
    {
        DeliveryOptions = deliveryOptions ?? new InputDeliveryOptions(1, InputDeliveryOverflowPolicy.KeepLatest);
        DeliveryMode = deliveryMode;
        ReportFormatChanges = reportFormatChanges;
        ReportDiscontinuities = reportDiscontinuities;
    }

    public InputDeliveryOptions DeliveryOptions { get; }

    public CameraFrameDeliveryMode DeliveryMode { get; }

    public bool ReportFormatChanges { get; }

    public bool ReportDiscontinuities { get; }

    public static CameraSessionOptions PreviewDefault { get; } = new();

    public static CameraSessionOptions LossSensitiveDefault { get; } =
        new(new InputDeliveryOptions(4, InputDeliveryOverflowPolicy.DropNewest), CameraFrameDeliveryMode.LossSensitive);
}
