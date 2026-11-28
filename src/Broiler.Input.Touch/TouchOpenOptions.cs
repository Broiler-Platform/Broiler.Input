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

namespace Broiler.Input.Touch;

/// <summary>
/// Options for opening a <see cref="TouchInputDevice"/>.
/// </summary>
/// <param name="ReportPressure">
/// Deliver pressure with each contact. Devices without a pressure sensor report a nominal value, so
/// a consumer that treats pressure as meaningful should check the device capability rather than
/// this flag.
/// </param>
/// <param name="CancelContactsOnCaptureLoss">
/// Synthesize <see cref="TouchContactState.Cancelled"/> for every contact still down when the
/// device loses capture. Leaving it enabled is what keeps a backgrounded application from being
/// left with a contact that never lifts.
/// </param>
// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; CS=9; CL=2; Fingerprint=B8587A
// Hairs-Human:        PENDING
public sealed record TouchOpenOptions(bool ReportPressure = true, bool CancelContactsOnCaptureLoss = true);
