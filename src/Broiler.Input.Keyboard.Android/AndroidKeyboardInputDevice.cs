// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   11
// Annotated:        11/11
// Exempt:           5
// Human-reviewed:   0/11
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  2/10 max
// Unverified:       11
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using Broiler.Input.Android;
using System.Globalization;

namespace Broiler.Input.Keyboard.Android;

/// <summary>
/// A <see cref="KeyboardInputDevice"/> driven by Android <c>KeyEvent</c> data.
/// </summary>
/// <remarks>
/// This device handles keys: hardware keyboards, the D-pad, and the discrete keys a soft keyboard
/// sends. It is not the IME path — composed text arrives through
/// <c>Broiler.Input.Text.Android</c>, because an input method commits text through
/// <c>InputConnection</c> without ever synthesizing a key event. A host wires both and lets each
/// own its half.
/// </remarks>
// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=876032
// Hairs-Human:        PENDING
public sealed class AndroidKeyboardInputDevice(InputDeviceDescriptor descriptor, AndroidUptimeInputClock clock,
    KeyboardOpenOptions? options = null) : KeyboardInputDevice(descriptor, clock), IAndroidInputDevice
{
    private readonly AndroidUptimeInputClock _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    private readonly KeyboardOpenOptions _options = options ?? new KeyboardOpenOptions();
    private readonly HashSet<int> _downKeys = [];

    /// <summary>The Android key codes currently held down.</summary>
    public IReadOnlyCollection<int> DownKeys => _downKeys;

    /// <summary>
    /// Translates one <c>KeyEvent</c>, raising a key event and — when the key produces a character
    /// and text delivery is enabled — a text event.
    /// </summary>
    /// <returns>True when the event produced at least one input event.</returns>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A426C5
    // Hairs-Human:        PENDING
    public bool ProcessKeyEvent(in AndroidKeyEventSample sample)
    {
        ThrowIfDisposed();

        _clock.Observe(sample.EventTimeMilliseconds);

        if (!CanDeliverInput)
            return false;

        return sample.Action switch
        {
            AndroidKeyEventConstants.ActionDown => ProcessTransition(sample, KeyboardKeyTransition.Down),
            AndroidKeyEventConstants.ActionUp => ProcessTransition(sample, KeyboardKeyTransition.Up),

            // ACTION_MULTIPLE with KEYCODE_UNKNOWN carries a string of characters that has no key
            // equivalent at all; the host passes the characters through as text.
            AndroidKeyEventConstants.ActionMultiple => ProcessRepeatedKey(sample),

            _ => false,
        };
    }

    /// <summary>
    /// Delivers a batch of characters that arrived without a corresponding key, which is what
    /// <c>ACTION_MULTIPLE</c> with <c>KEYCODE_UNKNOWN</c> represents.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=FEAA2E
    // Hairs-Human:        PENDING
    public bool ProcessCharacters(string characters, long eventTimeMilliseconds)
    {
        ThrowIfDisposed();

        if (string.IsNullOrEmpty(characters) || !_options.ReceiveText)
            return false;

        _clock.Observe(eventTimeMilliseconds);

        if (!CanDeliverInput)
            return false;

        RaiseTextInput(new KeyboardTextEvent(NextEventHeader(AndroidUptimeInputClock.FromUptimeMilliseconds(eventTimeMilliseconds)),
            characters, IsSystemText: false, InputEventSource.Raw));

        return true;
    }

    /// <summary>
    /// Releases every key still held. The host calls this on focus loss, because Android does not
    /// deliver a key-up for a key that was down when the window went away.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=422C0C
    // Hairs-Human:        PENDING
    public bool ReleaseHeldKeys(string reason = "focus lost")
    {
        ThrowIfDisposed();

        if (_downKeys.Count == 0)
            return false;

        EmitDiagnostic(InputDiagnosticLevel.Information, "input.keyboard.release-held",
            new Dictionary<string, string>
            {
                ["reason"] = reason,
                ["keys"] = _downKeys.Count.ToString(CultureInfo.InvariantCulture),
            });

        int[] held = [.. _downKeys];
        _downKeys.Clear();

        foreach (int keyCode in held)
        {
            RaiseKeyChanged(new KeyboardKeyEvent(NextEventHeader(_clock.GetTimestamp()), AndroidKeyboardKeyMap.ToKeyboardKey(keyCode),
                KeyboardKeyTransition.Up, KeyboardModifierState.None, keyCode, 0, 0, AndroidKeyboardKeyMap.IsExtendedKey(keyCode),
                WasDown: true, AndroidKeyboardKeyMap.ToKeyLocation(keyCode), InputEventSource.Synthetic));
        }

        return true;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=CACF09
    // Hairs-Human:        PENDING
    void IAndroidInputDevice.NotifyRemoved(InputFault fault)
    {
        ReleaseHeldKeys("device removed");
        MarkUnavailable(fault);
    }

    void IAndroidInputDevice.NotifyCaptureLost(string reason) => ReleaseHeldKeys(reason);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=821EE2
    // Hairs-Human:        PENDING
    protected override void Dispose(bool disposing)
    {
        _downKeys.Clear();
        base.Dispose(disposing);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=89050E
    // Hairs-Human:        PENDING
    private bool ProcessTransition(in AndroidKeyEventSample sample, KeyboardKeyTransition transition)
    {
        bool wasDown = _downKeys.Contains(sample.KeyCode);

        if (transition == KeyboardKeyTransition.Down)
            _downKeys.Add(sample.KeyCode);
        else
            _downKeys.Remove(sample.KeyCode);

        RaiseKeyChanged(new KeyboardKeyEvent(NextEventHeader(AndroidUptimeInputClock.FromUptimeMilliseconds(sample.EventTimeMilliseconds)),
            AndroidKeyboardKeyMap.ToKeyboardKey(sample.KeyCode), transition, AndroidModifierTranslation.FromMetaState(sample.MetaState),
            sample.KeyCode, sample.ScanCode, sample.RepeatCount + 1, AndroidKeyboardKeyMap.IsExtendedKey(sample.KeyCode), wasDown,
            AndroidKeyboardKeyMap.ToKeyLocation(sample.KeyCode), InputEventSource.Raw, sample.IsSystemKey));

        if (transition == KeyboardKeyTransition.Down)
            RaiseTextForKey(sample);

        return true;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8FF284
    // Hairs-Human:        PENDING
    private bool ProcessRepeatedKey(in AndroidKeyEventSample sample)
    {
        if (sample.KeyCode == AndroidKeyEventConstants.KeycodeUnknown)
            return false;

        // ACTION_MULTIPLE on a real key code means the key repeated while the window was not
        // reading events. Deliver it as a down/up pair per repeat so no consumer sees a key that
        // goes down without coming back up.
        int repeats = Math.Max(1, sample.RepeatCount);
        for (int index = 0; index < repeats; index++)
        {
            ProcessTransition(sample, KeyboardKeyTransition.Down);
            ProcessTransition(sample, KeyboardKeyTransition.Up);
        }

        return true;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=6B642C
    // Hairs-Human:        PENDING
    private void RaiseTextForKey(in AndroidKeyEventSample sample)
    {
        if (!_options.ReceiveText || sample.UnicodeChar == 0)
            return;

        string? text = ToText(sample.UnicodeChar);
        if (text is null)
            return;

        RaiseTextInput(new KeyboardTextEvent(NextEventHeader(AndroidUptimeInputClock.FromUptimeMilliseconds(sample.EventTimeMilliseconds)),
            text, sample.IsSystemKey, InputEventSource.Raw));
    }

    /// <summary>
    /// Converts a <c>getUnicodeChar</c> result into text, filtering the control characters that
    /// have their own key events and would otherwise be inserted into a document as garbage.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E022C1
    // Hairs-Human:        PENDING
    internal static string? ToText(int unicodeChar)
    {
        // The combining-accent flag marks a dead key whose character is not yet resolved. Dead-key
        // sequences belong to the IME path, so nothing is delivered here.
        const int CombiningAccentFlag = unchecked((int)0x80000000);
        if (unicodeChar == 0 || (unicodeChar & CombiningAccentFlag) != 0)
            return null;

        if (unicodeChar < 0x20 || unicodeChar == 0x7F)
            return null;

        if (!IsValidUnicodeScalar(unicodeChar))
            return null;

        return char.ConvertFromUtf32(unicodeChar);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6AA5E2
    // Hairs-Human:        PENDING
    private static bool IsValidUnicodeScalar(int value) => value >= 0 && value <= 0x10FFFF && (value < 0xD800 || value > 0xDFFF);
}
