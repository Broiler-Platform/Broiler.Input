// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   1
// Annotated:        1/1
// Exempt:           0
// Human-reviewed:   0/1
// IP risk:          None
// Security risk:    None
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       1
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Input.Android;

/// <summary>
/// One pointer's data inside a <see cref="AndroidMotionSample"/>, mirroring the per-pointer-index
/// accessors on <c>MotionEvent</c>.
/// </summary>
/// <param name="PointerId">
/// <c>MotionEvent.getPointerId(index)</c>. Stable for the lifetime of a contact, which is what
/// makes multi-touch tracking possible; the pointer <em>index</em> is not stable and must not be
/// used as an identity.
/// </param>
/// <param name="X">Horizontal position in physical pixels, relative to the receiving view.</param>
/// <param name="Y">Vertical position in physical pixels, relative to the receiving view.</param>
/// <param name="Pressure">
/// <c>MotionEvent.getPressure(index)</c>. Nominally 0..1, but Android documents that some devices
/// report above 1; translation clamps it.
/// </param>
/// <param name="ToolType">One of the <c>ToolType*</c> values on <see cref="AndroidMotionEventConstants"/>.</param>
/// <param name="OrientationRadians">
/// <c>AXIS_ORIENTATION</c>. For a stylus, the direction the tip points, where 0 is away from the
/// user.
/// </param>
/// <param name="TiltRadians">
/// <c>AXIS_TILT</c>. The angle between the stylus and the surface normal, 0 when perpendicular.
/// </param>
// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=DF607E
// Hairs-Human:        PENDING
public readonly record struct AndroidPointerSample(int PointerId, float X, float Y, float Pressure = 0f,
    int ToolType = AndroidMotionEventConstants.ToolTypeFinger, float OrientationRadians = 0f, float TiltRadians = 0f);
