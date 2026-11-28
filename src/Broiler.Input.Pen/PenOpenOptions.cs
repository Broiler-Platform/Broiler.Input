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

namespace Broiler.Input.Pen;

/// <summary>
/// Options for opening a <see cref="PenInputDevice"/>.
/// </summary>
/// <param name="ReportHover">
/// Deliver <see cref="PenContactState.Hover"/> while the pen is detected above the surface but not
/// touching it.
/// </param>
/// <param name="ReportTilt">Deliver tilt angles when the device reports them.</param>
/// <param name="CancelContactsOnCaptureLoss">
/// Synthesize <see cref="PenContactState.Cancelled"/> when the device loses capture with the pen
/// down.
/// </param>
// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; CS=9; CL=2; Fingerprint=072F06
// Hairs-Human:        PENDING
public sealed record PenOpenOptions(bool ReportHover = true, bool ReportTilt = true, bool CancelContactsOnCaptureLoss = true);
