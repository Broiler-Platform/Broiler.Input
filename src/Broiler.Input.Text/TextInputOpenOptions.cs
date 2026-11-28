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

namespace Broiler.Input.Text;

/// <summary>
/// Options for opening a <see cref="TextInputDevice"/>.
/// </summary>
/// <param name="ReportComposition">
/// Deliver <see cref="TextCompositionEvent"/> while an input method is composing. Turning it off
/// leaves only committed text, which loses the pre-edit an IME needs to display inline.
/// </param>
/// <param name="CancelCompositionOnFocusLoss">
/// Emit <see cref="TextCompositionState.Cancelled"/> for an in-flight composition when the editor
/// loses focus, rather than leaving a stale pre-edit in the document.
/// </param>
// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; CS=9; CL=2; Fingerprint=9A4548
// Hairs-Human:        PENDING
public sealed record TextInputOpenOptions(bool ReportComposition = true, bool CancelCompositionOnFocusLoss = true);
