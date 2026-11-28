// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           0
// Human-reviewed:   0/3
// IP risk:          None
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Input;

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; CS=9; CL=2; Fingerprint=C008B8
// Hairs-Human:        PENDING
public readonly record struct InputPoint(double X, double Y, string CoordinateSpace)
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=E43431
    // Hairs-Human:        PENDING
    public static InputPoint ClientPixels(double x, double y) => new(x, y, "client-pixels");

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=96D944
    // Hairs-Human:        PENDING
    public static InputPoint ClientDeviceIndependentPixels(double x, double y) => new(x, y, "client-dip");
}
