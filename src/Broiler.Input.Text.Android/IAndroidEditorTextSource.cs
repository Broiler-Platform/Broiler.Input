// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   5
// Annotated:        5/5
// Exempt:           0
// Human-reviewed:   0/5
// IP risk:          None
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       5
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Input.Text.Android;

/// <summary>
/// The editor's answers to the questions an input method asks.
/// </summary>
/// <remarks>
/// <c>InputConnection</c> is a two-way protocol. Alongside the text an IME sends, it queries the
/// editor — text around the cursor, the current selection — to decide what to compose, how to
/// auto-capitalise, and which candidates to offer. <c>IUiTextInputHost</c> exposes only
/// <c>PublishCaret</c>/<c>ClearCaret</c> today and cannot answer any of it.
///
/// This interface is the Android-side statement of what is missing. The editor-side contract itself
/// belongs in Broiler.UI, because Windows TSF and browser composition need the same queries; when
/// that lands, this becomes a thin adapter over it rather than a parallel abstraction. Until then
/// the host implements it directly over whatever editor it is driving, and an implementation that
/// returns empty strings degrades an IME rather than breaking it.
/// </remarks>
// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=99C0C6
// Hairs-Human:        PENDING
public interface IAndroidEditorTextSource
{
    /// <summary>
    /// Text immediately before the cursor, at most <paramref name="maxLength"/> UTF-16 code units.
    /// Backs <c>InputConnection.getTextBeforeCursor</c>.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=B8A242
    // Hairs-Human:        PENDING
    string GetTextBeforeCursor(int maxLength);

    /// <summary>
    /// Text immediately after the cursor, at most <paramref name="maxLength"/> UTF-16 code units.
    /// Backs <c>InputConnection.getTextAfterCursor</c>.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=57D6D7
    // Hairs-Human:        PENDING
    string GetTextAfterCursor(int maxLength);

    /// <summary>The selected text, or an empty string for a caret. Backs <c>getSelectedText</c>.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=AC4796
    // Hairs-Human:        PENDING
    string GetSelectedText();

    /// <summary>The current selection and composing region. Backs <c>getExtractedText</c> reporting.</summary>
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=E0E78C
    // Hairs-Human:        PENDING
    AndroidEditorSelection GetSelection();
}
