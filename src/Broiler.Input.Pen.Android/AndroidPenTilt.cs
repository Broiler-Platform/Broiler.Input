// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           0
// Human-reviewed:   0/3
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Pen.Android;

/// <summary>
/// Converts Android's polar stylus orientation into the Cartesian tilt pair Broiler reports.
/// </summary>
/// <remarks>
/// Android describes stylus attitude with two axes: <c>AXIS_TILT</c>, the angle away from the
/// surface normal, and <c>AXIS_ORIENTATION</c>, the compass direction the tip points, where 0 is
/// away from the user and positive rotates clockwise. <see cref="PenContactEvent"/> instead carries
/// <c>TiltX</c>/<c>TiltY</c>, the plane angles used by W3C Pointer Events: <c>TiltX</c> positive
/// toward the right of the screen and <c>TiltY</c> positive toward the user.
///
/// The conversion is the standard one, but its sign convention has not been checked against a real
/// digitizer — that is part of the pen half of the phase A2 exit gate, which requires hardware.
/// Both axes are reported in degrees.
/// </remarks>
// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=50E353
// Hairs-Human:        PENDING
public static class AndroidPenTilt
{
    /// <summary>Converts (tilt, orientation) in radians into (tiltX, tiltY) in degrees.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E0B292
    // Hairs-Human:        PENDING
    public static (double TiltX, double TiltY) ToDegrees(double tiltRadians, double orientationRadians)
    {
        if (!double.IsFinite(tiltRadians) || !double.IsFinite(orientationRadians) || tiltRadians == 0)
            return (0, 0);

        double sinTilt = Math.Sin(tiltRadians);
        double cosTilt = Math.Cos(tiltRadians);

        double tiltXRadians = Math.Atan2(sinTilt * Math.Sin(orientationRadians), cosTilt);

        // Negated because Android measures orientation 0 as pointing away from the user while
        // Pointer Events treats positive TiltY as tilting toward the user.
        double tiltYRadians = Math.Atan2(-sinTilt * Math.Cos(orientationRadians), cosTilt);

        return (RadiansToDegrees(tiltXRadians), RadiansToDegrees(tiltYRadians));
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=470C62
    // Hairs-Human:        PENDING
    private static double RadiansToDegrees(double radians) => radians * 180.0 / Math.PI;
}
