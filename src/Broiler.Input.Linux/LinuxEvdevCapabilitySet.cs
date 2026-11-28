// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   14
// Annotated:        14/14
// Exempt:           5
// Human-reviewed:   0/14
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       14
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Broiler.Input.Linux;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=2F41DF
// Hairs-Human:        PENDING
public sealed class LinuxEvdevCapabilitySet(IEnumerable<int>? eventTypes = null, IEnumerable<int>? keyCodes = null, 
    IEnumerable<int>? relativeAxes = null, IEnumerable<int>? absoluteAxes = null)
{
    private readonly HashSet<int> _eventTypes = [.. eventTypes ?? []];
    private readonly HashSet<int> _keyCodes = [.. keyCodes ?? []];
    private readonly HashSet<int> _relativeAxes = [.. relativeAxes ?? []];
    private readonly HashSet<int> _absoluteAxes = [.. absoluteAxes ?? []];

    public static LinuxEvdevCapabilitySet Empty { get; } = new();

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=872F44
    // Hairs-Human:        PENDING
    public IReadOnlyList<int> EventTypes => Sorted(_eventTypes);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=7D79B9
    // Hairs-Human:        PENDING
    public IReadOnlyList<int> KeyCodes => Sorted(_keyCodes);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=70EA4F
    // Hairs-Human:        PENDING
    public IReadOnlyList<int> RelativeAxes => Sorted(_relativeAxes);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=2C486B
    // Hairs-Human:        PENDING
    public IReadOnlyList<int> AbsoluteAxes => Sorted(_absoluteAxes);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=4CE9D5
    // Hairs-Human:        PENDING
    public bool HasEventType(int type) => _eventTypes.Contains(type);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=48161A
    // Hairs-Human:        PENDING
    public bool HasKeyCode(int code) => _keyCodes.Contains(code);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B6C7A6
    // Hairs-Human:        PENDING
    public bool HasRelativeAxis(int axis) => _relativeAxes.Contains(axis);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=96ECF3
    // Hairs-Human:        PENDING
    public bool HasAbsoluteAxis(int axis) => _absoluteAxes.Contains(axis);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=C2EE78
    // Hairs-Human:        PENDING
    public bool IsKeyboard => HasEventType(LinuxEvdevConstants.EvKey) &&
        _keyCodes.Any(static code => code is >= LinuxEvdevConstants.KeyEsc and < LinuxEvdevConstants.BtnMisc);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=096AC1
    // Hairs-Human:        PENDING
    public bool IsMouse =>
        HasEventType(LinuxEvdevConstants.EvKey) &&
        HasEventType(LinuxEvdevConstants.EvRel) &&
        (HasRelativeAxis(LinuxEvdevConstants.RelX) || HasRelativeAxis(LinuxEvdevConstants.RelY)) &&
        (HasKeyCode(LinuxEvdevConstants.BtnLeft) ||
         HasKeyCode(LinuxEvdevConstants.BtnRight) ||
         HasKeyCode(LinuxEvdevConstants.BtnMiddle) ||
         HasKeyCode(LinuxEvdevConstants.BtnSide) ||
         HasKeyCode(LinuxEvdevConstants.BtnExtra));

    /// <summary>
    /// A touchpad (or absolute pointer): reports absolute X/Y with a touch or
    /// click contact. These do not emit EV_REL, so <see cref="IsMouse"/> skips
    /// them; the mouse pipeline treats them as an absolute pointing device.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=667A21
    // Hairs-Human:        PENDING
    public bool IsTouchpad =>
        HasEventType(LinuxEvdevConstants.EvAbs) &&
        HasAbsoluteAxis(LinuxEvdevConstants.AbsX) &&
        HasAbsoluteAxis(LinuxEvdevConstants.AbsY) &&
        (HasKeyCode(LinuxEvdevConstants.BtnTouch) ||
         HasKeyCode(LinuxEvdevConstants.BtnToolFinger) ||
         HasKeyCode(LinuxEvdevConstants.BtnLeft));

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=05F36C
    // Hairs-Human:        PENDING
    public static IReadOnlyList<int> ParseSysfsBitmap(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return [];

        string[] words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        List<int> bits = [];
        int wordIndex = 0;

        for (int i = words.Length - 1; i >= 0; i--, wordIndex++)
        {
            string word = words[i].Trim();
            
            if (word.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                word = word[2..];

            if (!ulong.TryParse(word, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ulong value))
                continue;

            for (int bit = 0; bit < 64; bit++)
            {
                if (((value >> bit) & 1UL) != 0)
                    bits.Add((wordIndex * 64) + bit);
            }
        }

        bits.Sort();
        return bits;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=9975DE
    // Hairs-Human:        PENDING
    private static IReadOnlyList<int> Sorted(HashSet<int> values)
    {
        int[] sorted = [.. values];
        Array.Sort(sorted);
        return sorted;
    }
}
