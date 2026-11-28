// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   10
// Annotated:        10/10
// Exempt:           6
// Human-reviewed:   0/10
// IP risk:          Low
// Security risk:    High
// Criteria:         6/6
// Resource impact:  4/10 max
// Unverified:       10
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Threading.Tasks;
using System.Threading;
using Broiler.Input.Linux;

namespace Broiler.Input.Keyboard.Linux;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=372AED
// Hairs-Falsified-If: Concurrent OpenAsync/CloseAsync/DisposeAsync calls race on _stream without synchronization, risking a leaked LinuxEventDeviceStream handle or starting a read loop on a disposed stream.
// Hairs-Human:        PENDING
public sealed class LinuxKeyboardInputDevice : KeyboardInputDevice
{
    private readonly string _eventPath;
    private readonly string _eventName;
    private readonly int _pollTimeoutMilliseconds;
    private readonly LinuxKeyboardEventTranslator _translator = new();
    private LinuxEventDeviceStream? _stream;
    private readonly LinuxReadLoopSession _readLoop = new();

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=E6253C
    // Hairs-Human:        PENDING
    public LinuxKeyboardInputDevice(InputDeviceDescriptor descriptor, string eventPath, string eventName,
        int pollTimeoutMilliseconds, IInputClock? clock = null) : base(descriptor, clock)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(eventName);

        _eventPath = eventPath;
        _eventName = eventName;
        _pollTimeoutMilliseconds = pollTimeoutMilliseconds <= 0 ? 50 : pollTimeoutMilliseconds;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=1108C7
    // Hairs-Falsified-If: Uncoordinated concurrent OpenAsync calls can overwrite _stream without disposing the prior LinuxEventDeviceStream handle.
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
            _stream = stream;
        }
        catch
        {
            stream.Dispose();
            throw;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=3BC38E
    // Hairs-Falsified-If: _stream is not synchronized or rechecked after awaiting base.StartAsync, allowing CloseAsync or DisposeAsync during the await to dispose and null _stream before LinuxEventDeviceReadLoop starts.
    // Hairs-Human:        PENDING
    public override async ValueTask StartAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ThrowIfDisposed();

        if (State == InputDeviceState.Running)
            return;

        if (_stream is null)
            throw new InvalidOperationException("The Linux keyboard event device must be open before it can be started.");

        await base.StartAsync(cancellationToken).ConfigureAwait(false);
        LinuxEventDeviceReadLoop loop = new(_stream, _pollTimeoutMilliseconds);
        _readLoop.Start(token => loop.Run(ProcessInputEvent, HandleReadFault, token), cancellationToken);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C2CB7B
    // Hairs-Human:        PENDING
    public override async ValueTask StopAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await _readLoop.StopAsync().ConfigureAwait(false);
        await base.StopAsync(cancellationToken).ConfigureAwait(false);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=A99935
    // Hairs-Falsified-If: _stream?.Dispose() and _stream = null are unsynchronized and skipped if _readLoop.StopAsync() throws, potentially leaking the LinuxEventDeviceStream handle.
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
    // Hairs-Falsified-If: If _readLoop.StopAsync() throws, _stream?.Dispose() is never executed, leaking the LinuxEventDeviceStream handle, and concurrent disposal can double-dispose _stream.
    // Hairs-Human:        PENDING
    public override async ValueTask DisposeAsync()
    {
        await _readLoop.StopAsync().ConfigureAwait(false);
        _stream?.Dispose();
        _stream = null;
        await base.DisposeAsync().ConfigureAwait(false);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=0B8F47
    // Hairs-Falsified-If: Calling _readLoop.StopAsync().AsTask().GetAwaiter().GetResult() on a SynchronizationContext-bound thread can deadlock, and an exception from StopAsync skips _stream?.Dispose().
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

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=AB9F2E
    // Hairs-Human:        PENDING
    private void ProcessInputEvent(LinuxInputEvent inputEvent)
    {
        if (_translator.TryTranslate(inputEvent, timestamp => NextEventHeader(timestamp), out KeyboardKeyEvent keyboardEvent))
            RaiseKeyChanged(keyboardEvent);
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
