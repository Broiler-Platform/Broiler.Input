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
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Input.Text.Android;

/// <summary>
/// The editor state an input method needs to reason about: where the selection is, and which span
/// (if any) is currently being composed.
/// </summary>
/// <param name="SelectionStart">Start offset of the selection, in UTF-16 code units.</param>
/// <param name="SelectionEnd">End offset of the selection. Equal to the start for a caret.</param>
/// <param name="ComposingStart">Start of the composing region, or -1 when nothing is composing.</param>
/// <param name="ComposingEnd">End of the composing region, or -1 when nothing is composing.</param>
// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=132B88
// Hairs-Human:        PENDING
public readonly record struct AndroidEditorSelection(int SelectionStart, int SelectionEnd, 
    int ComposingStart = -1, int ComposingEnd = -1)
{
    /// <summary>True when a composing region is active.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A76E21
    // Hairs-Human:        PENDING
    public bool HasComposingRegion => ComposingStart >= 0 && ComposingEnd >= ComposingStart;

    /// <summary>True when the selection is an insertion point rather than a range.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=61EA18
    // Hairs-Human:        PENDING
    public bool IsCaret => SelectionStart == SelectionEnd;
}
