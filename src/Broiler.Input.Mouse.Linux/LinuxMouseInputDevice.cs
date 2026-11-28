// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   12
// Annotated:        12/12
// Exempt:           8
// Human-reviewed:   0/12
// IP risk:          Low
// Security risk:    High
// Criteria:         6/6
// Resource impact:  4/10 max
// Unverified:       12
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Broiler.Input.Linux;

namespace Broiler.Input.Mouse.Linux;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=C6D3EC
// Hairs-Falsified-If: _stream or _readLoop is leaked, double-disposed, or accessed concurrently without synchronization across OpenAsync, StartAsync, CloseAsync, and Dispose/DisposeAsync.
// Hairs-Human:        PENDING
public sealed class LinuxMouseInputDevice : MouseInputDevice
{
    private readonly MouseOpenOptions _options;
    private readonly string _eventPath;
    private readonly string _eventName;
    private readonly int _pollTimeoutMilliseconds;
    private readonly LinuxPointerMotionMode _motionMode;
    private LinuxMouseEventTranslator _translator = new();
    private LinuxEventDeviceStream? _stream;
    private readonly LinuxReadLoopSession _readLoop = new();

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=79F1F8
    // Hairs-Human:        PENDING
    public LinuxMouseInputDevice(InputDeviceDescriptor descriptor, MouseOpenOptions options, string eventPath, string eventName,
        int pollTimeoutMilliseconds, IInputClock? clock = null, LinuxPointerMotionMode motionMode = LinuxPointerMotionMode.Relative)
        : base(descriptor, clock)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));

        ArgumentException.ThrowIfNullOrWhiteSpace(eventPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(eventName);

        _eventPath = eventPath;
        _eventName = eventName;
        _pollTimeoutMilliseconds = pollTimeoutMilliseconds <= 0 ? 50 : pollTimeoutMilliseconds;
        _motionMode = motionMode;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=C16456
    // Hairs-Falsified-If: LinuxEventDeviceStream.Open succeeds but a subsequent failure in base.OpenAsync or CreateTranslator fails to dispose stream, or OpenAsync races with CloseAsync/Dispose leaving _stream leaked.
    // Hairs-Human:        PENDING
    public override async ValueTask OpenAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ThrowIfDisposed();

        if (State is InputDeviceState.Open or InputDeviceState.Running)
            return;

        LinuxEventDeviceStream stream = LinuxEventDeviceStream.Open(_eventPath, _eventName);

        try
        {
            await base.OpenAsync(cancellationToken).ConfigureAwait(false);
            _translator = CreateTranslator(stream);
            _stream = stream;
        }
        catch
        {
            stream.Dispose();
            throw;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=F8B5A5
    // Hairs-Human:        PENDING
    private LinuxMouseEventTranslator CreateTranslator(LinuxEventDeviceStream stream)
    {
        if (_motionMode != LinuxPointerMotionMode.AbsoluteTouchpad)
            return new LinuxMouseEventTranslator();

        LinuxAbsAxis x = ReadAxis(stream, LinuxEvdevConstants.AbsX, LinuxEvdevConstants.AbsMtPositionX);
        LinuxAbsAxis y = ReadAxis(stream, LinuxEvdevConstants.AbsY, LinuxEvdevConstants.AbsMtPositionY);
        return new LinuxMouseEventTranslator(LinuxPointerMotionMode.AbsoluteTouchpad, x, y);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1B73ED
    // Hairs-Human:        PENDING
    private static LinuxAbsAxis ReadAxis(LinuxEventDeviceStream stream, ushort primary, ushort multitouch)
    {
        if (stream.TryGetAbsoluteAxis(primary, out int min, out int max, out int resolution) && max > min)
            return new LinuxAbsAxis(min, max, resolution);

        if (stream.TryGetAbsoluteAxis(multitouch, out min, out max, out resolution) && max > min)
            return new LinuxAbsAxis(min, max, resolution);

        return default;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=74AC0D
    // Hairs-Falsified-If: _readLoop.Start is invoked while _stream is closed or disposed concurrently, or base.StartAsync leaves device state inconsistent with the background read loop.
    // Hairs-Human:        PENDING
    public override async ValueTask StartAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ThrowIfDisposed();

        if (State == InputDeviceState.Running)
            return;

        if (_stream is null)
            throw new InvalidOperationException("The Linux mouse event device must be open before it can be started.");

        await base.StartAsync(cancellationToken).ConfigureAwait(false);
        
        LinuxEventDeviceReadLoop loop = new(_stream, _pollTimeoutMilliseconds);
        _readLoop.Start(token => loop.Run(ProcessInputEvent, HandleReadFault, token), cancellationToken);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=C2CB7B
    // Hairs-Human:        PENDING
    public override async ValueTask StopAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await _readLoop.StopAsync().ConfigureAwait(false);
        await base.StopAsync(cancellationToken).ConfigureAwait(false);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=A99935
    // Hairs-Falsified-If: _stream is not disposed or nulled after _readLoop.StopAsync(), or concurrent CloseAsync/Dispose calls access _stream unsafely.
    // Hairs-Human:        PENDING
    public override async ValueTask CloseAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await _readLoop.StopAsync().ConfigureAwait(false);
        _stream?.Dispose();
        _stream = null;
        await base.CloseAsync(cancellationToken).ConfigureAwait(false);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=F8F694
    // Hairs-Falsified-If: _readLoop.StopAsync() fails to complete before _stream is disposed or _stream is leaked or double-disposed on concurrent disposal.
    // Hairs-Human:        PENDING
    public override async ValueTask DisposeAsync()
    {
        await _readLoop.StopAsync().ConfigureAwait(false);
        _stream?.Dispose();
        _stream = null;
        await base.DisposeAsync().ConfigureAwait(false);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=0B8F47
    // Hairs-Falsified-If: _readLoop.StopAsync().AsTask().GetAwaiter().GetResult() deadlocks on a synchronization context or _stream is not disposed before base.Dispose.
    // Hairs-Human:        PENDING
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _readLoop.StopAsync().AsTask().GetAwaiter().GetResult();
            _stream?.Dispose();
            _stream = null;
        }

        base.Dispose(disposing);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=B9C518
    // Hairs-Human:        PENDING
    private void ProcessInputEvent(LinuxInputEvent inputEvent)
    {
        List<LinuxMouseTranslatedEvent> events = [];
        _translator.Process(inputEvent, timestamp => NextEventHeader(timestamp), _options, events);
        
        foreach (LinuxMouseTranslatedEvent input in events)
        {
            switch (input.Kind)
            {
                case LinuxMouseTranslatedEventKind.Move when input.Move is { } moved:
                    RaiseMoved(moved);
                    break;
                case LinuxMouseTranslatedEventKind.Button when input.Button is { } button:
                    RaiseButtonChanged(button);
                    break;
                case LinuxMouseTranslatedEventKind.Wheel when input.Wheel is { } wheel:
                    RaiseWheelChanged(wheel);
                    break;
            }
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=209EF0
    // Hairs-Human:        PENDING
    private void HandleReadFault(InputFault fault)
    {
        if (fault.Category == InputErrorCategory.DeviceRemoved)
            MarkUnavailable(fault);
        else if (fault.Category == InputErrorCategory.CaptureDiscontinuity)
            EmitDiagnostic(InputDiagnosticLevel.Warning, "input.linux.evdev.syn_dropped", errorCategory: fault.Category);
        else
            SetFault(fault);
    }

}
