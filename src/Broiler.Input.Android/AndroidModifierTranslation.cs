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

using Broiler.Input.Keyboard;

namespace Broiler.Input.Android;

/// <summary>
/// Translates an Android <c>metaState</c> bitfield into <see cref="KeyboardModifierState"/>.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=9CE04C
// Hairs-Human:        PENDING
public static class AndroidModifierTranslation
{
    /// <summary>
    /// Maps the meta-state bits Broiler models. Android reports both a general bit
    /// (<c>META_SHIFT_ON</c>) and side-specific bits (<c>META_SHIFT_LEFT_ON</c>); a side bit implies
    /// the general one, so the general flag is set whenever either is present.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B232DD
    // Hairs-Human:        PENDING
    public static KeyboardModifierState FromMetaState(int metaState)
    {
        KeyboardModifierState modifiers = KeyboardModifierState.None;

        if (Has(metaState, AndroidKeyEventConstants.MetaShiftLeftOn))
            modifiers |= KeyboardModifierState.Shift | KeyboardModifierState.LeftShift;
        if (Has(metaState, AndroidKeyEventConstants.MetaShiftRightOn))
            modifiers |= KeyboardModifierState.Shift | KeyboardModifierState.RightShift;
        if (Has(metaState, AndroidKeyEventConstants.MetaShiftOn))
            modifiers |= KeyboardModifierState.Shift;

        if (Has(metaState, AndroidKeyEventConstants.MetaCtrlLeftOn))
            modifiers |= KeyboardModifierState.Control | KeyboardModifierState.LeftControl;
        if (Has(metaState, AndroidKeyEventConstants.MetaCtrlRightOn))
            modifiers |= KeyboardModifierState.Control | KeyboardModifierState.RightControl;
        if (Has(metaState, AndroidKeyEventConstants.MetaCtrlOn))
            modifiers |= KeyboardModifierState.Control;

        if (Has(metaState, AndroidKeyEventConstants.MetaAltLeftOn))
            modifiers |= KeyboardModifierState.Alt | KeyboardModifierState.LeftAlt;
        if (Has(metaState, AndroidKeyEventConstants.MetaAltRightOn))
            modifiers |= KeyboardModifierState.Alt | KeyboardModifierState.RightAlt;
        if (Has(metaState, AndroidKeyEventConstants.MetaAltOn))
            modifiers |= KeyboardModifierState.Alt;

        // Broiler models the Meta/Super key with the Windows-key flags.
        if (Has(metaState, AndroidKeyEventConstants.MetaMetaLeftOn))
            modifiers |= KeyboardModifierState.LeftWindows;
        if (Has(metaState, AndroidKeyEventConstants.MetaMetaRightOn))
            modifiers |= KeyboardModifierState.RightWindows;
        if (Has(metaState, AndroidKeyEventConstants.MetaMetaOn) &&
            !Has(metaState, AndroidKeyEventConstants.MetaMetaLeftOn) &&
            !Has(metaState, AndroidKeyEventConstants.MetaMetaRightOn))
        {
            modifiers |= KeyboardModifierState.LeftWindows;
        }

        return modifiers;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=2AB3D1
    // Hairs-Human:        PENDING
    private static bool Has(int metaState, int flag) => (metaState & flag) == flag;
}
