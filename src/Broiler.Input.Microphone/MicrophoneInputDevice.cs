// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   10
// Annotated:        10/10
// Exempt:           4
// Human-reviewed:   0/10
// IP risk:          Low
// Security risk:    High
// Criteria:         3/3
// Resource impact:  2/10 max
// Unverified:       10
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Threading;

namespace Broiler.Input.Microphone;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=9; CL=2; Fingerprint=3E3CF1
// Hairs-Falsified-If: _captureState is read and written in TransitionCaptureTo without synchronization while _statisticsGate only guards _captureStatistics, allowing concurrent state transition races.
// Hairs-Human:        PENDING
public abstract class MicrophoneInputDevice : InputDevice
{
    private MicrophoneCaptureState _captureState = MicrophoneCaptureState.Stopped;
    private MicrophoneCaptureStatistics _captureStatistics;
    private readonly Lock _statisticsGate = new();

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=D85946
    // Hairs-Human:        PENDING
    protected MicrophoneInputDevice(InputDeviceDescriptor descriptor, IInputClock? clock = null, 
        IInputDiagnosticSink? diagnostics = null) : base(descriptor, clock, diagnostics)
    {
        if (descriptor.Kind != InputKind.Microphone)
            throw new ArgumentException("Microphone devices require a microphone descriptor.", nameof(descriptor));
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=86BDD2
    // Hairs-Human:        PENDING
    public event Action<MicrophoneBufferReadyEvent>? BufferReady;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=04D048
    // Hairs-Human:        PENDING
    public event Action<MicrophoneCaptureStateChangedEvent>? CaptureStateChanged;

    public MicrophoneCaptureState CaptureState => _captureState;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=2; Fingerprint=D9BDAE
    // Hairs-Falsified-If: Lock acquisition on _statisticsGate fails to serialize _captureStatistics reads against concurrent SetCaptureStatistics writes.
    // Hairs-Human:        PENDING
    public MicrophoneCaptureStatistics CaptureStatistics
    {
        get { lock (_statisticsGate) return _captureStatistics; }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=B1DBEA
    // Hairs-Human:        PENDING
    protected void RaiseBufferReady(MicrophoneBufferLease buffer, InputEventHeader? header = null)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        ThrowIfDisposed();

        BufferReady?.Invoke(new MicrophoneBufferReadyEvent(header ?? NextEventHeader(buffer.Timestamp), buffer));
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=2; Fingerprint=BBED29
    // Hairs-Falsified-If: Lock acquisition on _statisticsGate fails to serialize _captureStatistics writes against concurrent CaptureStatistics reads.
    // Hairs-Human:        PENDING
    protected void SetCaptureStatistics(MicrophoneCaptureStatistics statistics)
    {
        lock (_statisticsGate) _captureStatistics = statistics;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=BBAA55
    // Hairs-Human:        PENDING
    protected void TransitionCaptureTo(MicrophoneCaptureState state, InputFault? fault = null)
    {
        if (_captureState == state)
            return;

        MicrophoneCaptureState previous = _captureState;
        _captureState = state;
        CaptureStateChanged?.Invoke(new MicrophoneCaptureStateChangedEvent(previous, state, Clock.GetTimestamp(), fault));
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=1BF12F
    // Hairs-Human:        PENDING
    protected void MarkCaptureInvalidated(InputFault fault)
    {
        ArgumentNullException.ThrowIfNull(fault);
        TransitionCaptureTo(MicrophoneCaptureState.Invalidated, fault);
        if (State != InputDeviceState.Disposed)
            MarkUnavailable(fault);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=90EF09
    // Hairs-Human:        PENDING
    protected void MarkCaptureFaulted(InputFault fault)
    {
        ArgumentNullException.ThrowIfNull(fault);
        TransitionCaptureTo(MicrophoneCaptureState.Faulted, fault);
        if (State != InputDeviceState.Disposed)
            SetFault(fault);
    }
}
