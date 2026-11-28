// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   19
// Annotated:        19/19
// Exempt:           10
// Human-reviewed:   0/19
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  2/10 max
// Unverified:       19
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using Broiler.Input.Keyboard;
using Broiler.Input.Mouse;

namespace Broiler.Input.Legacy;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=5EA195
// Hairs-Human:        PENDING
public sealed class LegacyWindowInputAdapter : IDisposable
{
    private readonly KeyboardInputDevice? _keyboard;
    private readonly MouseInputDevice? _mouse;
    private readonly Action<KeyboardKeyEvent> _keyHandler;
    private readonly Action<KeyboardTextEvent> _textHandler;
    private readonly Action<MouseMoveEvent> _moveHandler;
    private readonly Action<MouseButtonEvent> _buttonHandler;
    private readonly Action<MouseWheelEvent> _wheelHandler;
    private readonly Action<MouseLeaveEvent> _leaveHandler;
    private readonly Action<MouseCaptureLostEvent> _captureLostHandler;
    private bool _disposed;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=739140
    // Hairs-Human:        PENDING
    public LegacyWindowInputAdapter(KeyboardInputDevice? keyboard, MouseInputDevice? mouse)
    {
        _keyboard = keyboard;
        _mouse = mouse;
        _keyHandler = OnKeyChanged;
        _textHandler = OnTextInput;
        _moveHandler = OnMouseMoved;
        _buttonHandler = OnMouseButtonChanged;
        _wheelHandler = OnMouseWheelChanged;
        _leaveHandler = OnMouseLeft;
        _captureLostHandler = OnMouseCaptureLost;

        if (_keyboard is not null)
        {
            _keyboard.KeyChanged += _keyHandler;
            _keyboard.TextInput += _textHandler;
        }

        if (_mouse is not null)
        {
            _mouse.Moved += _moveHandler;
            _mouse.ButtonChanged += _buttonHandler;
            _mouse.WheelChanged += _wheelHandler;
            _mouse.Left += _leaveHandler;
            _mouse.CaptureLost += _captureLostHandler;
        }
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=198230
    // Hairs-Human:        PENDING
    public event Action<LegacyPointerEvent>? PointerDown;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=20BAE5
    // Hairs-Human:        PENDING
    public event Action<LegacyPointerEvent>? PointerMove;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=A00AE1
    // Hairs-Human:        PENDING
    public event Action<LegacyPointerEvent>? PointerUp;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=B98083
    // Hairs-Human:        PENDING
    public event Action? PointerLeave;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=51886A
    // Hairs-Human:        PENDING
    public event Action? PointerCaptureLost;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=2B70EA
    // Hairs-Human:        PENDING
    public event Action<LegacyMouseWheelEvent>? MouseWheel;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=37C085
    // Hairs-Human:        PENDING
    public event Action<LegacyKeyEvent>? KeyDown;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=34213F
    // Hairs-Human:        PENDING
    public event Action<LegacyKeyEvent>? KeyUp;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; Fingerprint=A5843A
    // Hairs-Human:        PENDING
    public event Action<LegacyTextInputEvent>? TextInput;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=8CFDED
    // Hairs-Human:        PENDING
    public void Dispose()
    {
        if (_disposed)
            return;

        if (_keyboard is not null)
        {
            _keyboard.KeyChanged -= _keyHandler;
            _keyboard.TextInput -= _textHandler;
        }

        if (_mouse is not null)
        {
            _mouse.Moved -= _moveHandler;
            _mouse.ButtonChanged -= _buttonHandler;
            _mouse.WheelChanged -= _wheelHandler;
            _mouse.Left -= _leaveHandler;
            _mouse.CaptureLost -= _captureLostHandler;
        }

        _disposed = true;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=BE6832
    // Hairs-Human:        PENDING
    private void OnKeyChanged(KeyboardKeyEvent inputEvent)
    {
        LegacyKeyEvent legacyEvent = new(
            inputEvent.NativeKeyCode,
            (inputEvent.Modifiers & KeyboardModifierState.Control) != 0,
            (inputEvent.Modifiers & KeyboardModifierState.Shift) != 0,
            (inputEvent.Modifiers & KeyboardModifierState.Alt) != 0,
            inputEvent.ScanCode,
            inputEvent.Location,
            inputEvent.IsSystemKey);

        if (inputEvent.Transition == KeyboardKeyTransition.Down)
            KeyDown?.Invoke(legacyEvent);
        else
            KeyUp?.Invoke(legacyEvent);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=457A7B
    // Hairs-Human:        PENDING
    private void OnTextInput(KeyboardTextEvent inputEvent) => TextInput?.Invoke(new LegacyTextInputEvent(inputEvent.Text));

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=5004D4
    // Hairs-Human:        PENDING
    private void OnMouseMoved(MouseMoveEvent inputEvent) => PointerMove?.Invoke(new LegacyPointerEvent(inputEvent.Position, inputEvent.Buttons));

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=6B28BC
    // Hairs-Human:        PENDING
    private void OnMouseButtonChanged(MouseButtonEvent inputEvent)
    {
        LegacyPointerEvent legacyEvent = new(inputEvent.Position, inputEvent.Buttons, inputEvent.Button);

        if (inputEvent.Transition == MouseButtonTransition.Down)
            PointerDown?.Invoke(legacyEvent);
        else
            PointerUp?.Invoke(legacyEvent);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=500EC7
    // Hairs-Human:        PENDING
    private void OnMouseWheelChanged(MouseWheelEvent inputEvent) => MouseWheel?.Invoke(
        new LegacyMouseWheelEvent(inputEvent.Position, inputEvent.DeltaNotches, inputEvent.Buttons, inputEvent.Axis));

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=4EF699
    // Hairs-Human:        PENDING
    private void OnMouseLeft(MouseLeaveEvent inputEvent) => PointerLeave?.Invoke();

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=0BF3A7
    // Hairs-Human:        PENDING
    private void OnMouseCaptureLost(MouseCaptureLostEvent inputEvent) => PointerCaptureLost?.Invoke();
}
