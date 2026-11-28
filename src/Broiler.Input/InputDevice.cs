// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   16
// Annotated:        16/16
// Exempt:           11
// Human-reviewed:   0/16
// IP risk:          Low
// Security risk:    High
// Criteria:         3/3
// Resource impact:  2/10 max
// Unverified:       16
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Broiler.Input;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=9; CL=2; Fingerprint=F77F0A
// Hairs-Falsified-If: State transitions, StateChanged dispatch, and _disposed checks are unsynchronized and race with concurrent Dispose(bool) or async lifecycle calls.
// Hairs-Human:        PENDING
public abstract class InputDevice(InputDeviceDescriptor descriptor, IInputClock? clock = null,
    IInputDiagnosticSink? diagnostics = null) : IDisposable, IAsyncDisposable
{
    private readonly IInputClock _clock = clock ?? StopwatchInputClock.Shared;
    private long _sequenceNumber;
    private bool _disposed;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=0500DF
    // Hairs-Human:        PENDING
    public event EventHandler<InputDeviceStateChangedEventArgs>? StateChanged;

    public InputDeviceDescriptor Descriptor { get; } = descriptor ?? throw new ArgumentNullException(nameof(descriptor));

    public InputDeviceId Id => Descriptor.Id;

    public InputKind Kind => Descriptor.Kind;

    public string DisplayName => Descriptor.DisplayName;

    public InputDeviceState State { get; private set; } = InputDeviceState.Discovered;

    public InputFault? LastFault { get; private set; }

    protected IInputClock Clock => _clock;

    protected IInputDiagnosticSink Diagnostics { get; } = diagnostics ?? NullInputDiagnosticSink.Shared;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=FA5923
    // Hairs-Human:        PENDING
    protected bool CanDeliverInput => !_disposed && State == InputDeviceState.Running;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=1114E5
    // Hairs-Human:        PENDING
    public virtual ValueTask OpenAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ThrowIfDisposed();

        if (State is InputDeviceState.Open or InputDeviceState.Running)
            return ValueTask.CompletedTask;

        TransitionTo(InputDeviceState.Opening);
        TransitionTo(InputDeviceState.Open);

        return ValueTask.CompletedTask;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=C8ED9B
    // Hairs-Human:        PENDING
    public virtual ValueTask StartAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ThrowIfDisposed();

        if (State == InputDeviceState.Running)
            return ValueTask.CompletedTask;

        if (State is InputDeviceState.Discovered or InputDeviceState.Closed)
            throw new InvalidOperationException("The input device must be open before it can be started.");

        TransitionTo(InputDeviceState.Starting);
        TransitionTo(InputDeviceState.Running);

        return ValueTask.CompletedTask;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=4DD71D
    // Hairs-Human:        PENDING
    public virtual ValueTask StopAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ThrowIfDisposed();

        if (State != InputDeviceState.Running)
            return ValueTask.CompletedTask;

        TransitionTo(InputDeviceState.Stopping);
        TransitionTo(InputDeviceState.Open);

        return ValueTask.CompletedTask;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=621012
    // Hairs-Human:        PENDING
    public virtual ValueTask CloseAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ThrowIfDisposed();

        if (State == InputDeviceState.Running)
        {
            TransitionTo(InputDeviceState.Stopping);
            TransitionTo(InputDeviceState.Open);
        }

        if (State != InputDeviceState.Closed)
            TransitionTo(InputDeviceState.Closed);

        return ValueTask.CompletedTask;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=ABB50B
    // Hairs-Human:        PENDING
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=937966
    // Hairs-Human:        PENDING
    public virtual ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=2; Fingerprint=6FBC25
    // Hairs-Falsified-If: Non-atomic _disposed check-then-set allows concurrent or re-entrant disposal, and TransitionTo executes before _disposed is set while ignoring the disposing flag.
    // Hairs-Human:        PENDING
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        if (State == InputDeviceState.Running)
        {
            TransitionTo(InputDeviceState.Stopping);
            TransitionTo(InputDeviceState.Open);
        }

        TransitionTo(InputDeviceState.Disposed);
        _disposed = true;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=A53E0F
    // Hairs-Falsified-If: Increments _sequenceNumber and issues headers without checking _disposed or device State, allowing events to be stamped after disposal.
    // Hairs-Human:        PENDING
    protected InputEventHeader NextEventHeader(InputTimestamp? timestamp = null)
    {
        long sequence = Interlocked.Increment(ref _sequenceNumber);
        return new InputEventHeader(Id, timestamp is { IsValid: true } value ? value : _clock.GetTimestamp(), sequence);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=ED7D74
    // Hairs-Human:        PENDING
    protected void TransitionTo(InputDeviceState state)
    {
        if (State == state)
            return;

        InputDeviceState previous = State;
        State = state;

        EmitDiagnostic(InputDiagnosticLevel.Information, "input.device.state",
            new Dictionary<string, string>
            {
                ["previous"] = previous.ToString(),
                ["current"] = state.ToString(),
            });
        StateChanged?.Invoke(this, new InputDeviceStateChangedEventArgs(previous, state, _clock.GetTimestamp()));
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=0F0EE3
    // Hairs-Human:        PENDING
    protected void SetFault(InputFault fault)
    {
        LastFault = fault ?? throw new ArgumentNullException(nameof(fault));

        EmitDiagnostic(InputDiagnosticLevel.Error, "input.device.fault",
            new Dictionary<string, string>
            {
                ["category"] = fault.Category.ToString(),
                ["message"] = fault.Message,
            },
            fault.Category);
        TransitionTo(InputDeviceState.Faulted);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=AE6FF8
    // Hairs-Human:        PENDING
    protected void MarkUnavailable(InputFault? fault = null)
    {
        LastFault = fault;

        if (fault is not null)
        {
            EmitDiagnostic(InputDiagnosticLevel.Warning, "input.device.unavailable",
                new Dictionary<string, string>
                {
                    ["category"] = fault.Category.ToString(),
                    ["message"] = fault.Message,
                },
                fault.Category);
        }

        TransitionTo(InputDeviceState.Unavailable);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=2D1EF0
    // Hairs-Human:        PENDING
    protected void EmitDiagnostic(InputDiagnosticLevel level, string name,
        IReadOnlyDictionary<string, string>? properties = null, InputErrorCategory? errorCategory = null) => 
            Diagnostics.Write(new InputDiagnosticEvent(level, name, _clock.GetTimestamp(), Id, errorCategory, properties));

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=2E1D4B
    // Hairs-Human:        PENDING
    protected void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);
}
