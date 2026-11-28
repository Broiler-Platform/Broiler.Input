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
// Security risk:    High
// Criteria:         3/3
// Resource impact:  2/10 max
// Unverified:       11
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Threading;
using Broiler.Input;

namespace Broiler.Input.Camera;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=9; CL=2; Fingerprint=4FB729
// Hairs-Falsified-If: _captureState or NegotiatedFormat transitions race with concurrent RaiseFrameReady/SetCaptureStatistics calls because only _captureStatistics is guarded by _statisticsGate.
// Hairs-Human:        PENDING
public abstract class CameraInputDevice : InputDevice
{
    private CameraCaptureState _captureState = CameraCaptureState.Stopped;
    private CameraCaptureStatistics _captureStatistics;
    private readonly Lock _statisticsGate = new();

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=01A5D2
    // Hairs-Human:        PENDING
    protected CameraInputDevice(InputDeviceDescriptor descriptor, IInputClock? clock = null,
        IInputDiagnosticSink? diagnostics = null) : base(descriptor, clock, diagnostics)
    {
        if (descriptor.Kind != InputKind.Camera)
            throw new ArgumentException("Camera devices require a camera descriptor.", nameof(descriptor));
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=59E48D
    // Hairs-Human:        PENDING
    public event Action<CameraFrameReadyEvent>? FrameReady;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=D2B05B
    // Hairs-Human:        PENDING
    public event Action<CameraCaptureStateChangedEvent>? CaptureStateChanged;

    public CameraCaptureState CaptureState => _captureState;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=2; Fingerprint=64504A
    // Hairs-Falsified-If: Reading CaptureStatistics under _statisticsGate deadlocks if a caller holds _statisticsGate or returns torn state if _captureStatistics contains mutable references.
    // Hairs-Human:        PENDING
    public CameraCaptureStatistics CaptureStatistics
    {
        get { lock (_statisticsGate) return _captureStatistics; }
    }

    public CameraFormat? NegotiatedFormat { get; private set; }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=FC0C07
    // Hairs-Human:        PENDING
    protected void RaiseFrameReady(CameraFrameLease frame, InputEventHeader? header = null)
    {
        ArgumentNullException.ThrowIfNull(frame);
        ThrowIfDisposed();

        FrameReady?.Invoke(new CameraFrameReadyEvent(header ?? NextEventHeader(frame.Timestamp), frame));
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=C2B460
    // Hairs-Human:        PENDING
    protected void SetNegotiatedFormat(CameraFormat format) => NegotiatedFormat = format ?? throw new ArgumentNullException(nameof(format));

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=2; Fingerprint=B639AA
    // Hairs-Falsified-If: Writing _captureStatistics under _statisticsGate fails to serialize against other device state transitions or deadlocks on lock reentrancy.
    // Hairs-Human:        PENDING
    protected void SetCaptureStatistics(CameraCaptureStatistics statistics)
    {
        lock (_statisticsGate) _captureStatistics = statistics;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=843E61
    // Hairs-Human:        PENDING
    protected void TransitionCaptureTo(CameraCaptureState state, InputFault? fault = null)
    {
        if (_captureState == state)
            return;

        CameraCaptureState previous = _captureState;
        _captureState = state;
        
        CaptureStateChanged?.Invoke(new CameraCaptureStateChangedEvent(previous, state, Clock.GetTimestamp(), fault));
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=BF970A
    // Hairs-Human:        PENDING
    protected void MarkCaptureInvalidated(InputFault fault)
    {
        ArgumentNullException.ThrowIfNull(fault);
        TransitionCaptureTo(CameraCaptureState.Invalidated, fault);
        if (State != InputDeviceState.Disposed)
            MarkUnavailable(fault);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=0D5A1E
    // Hairs-Human:        PENDING
    protected void MarkCaptureFaulted(InputFault fault)
    {
        ArgumentNullException.ThrowIfNull(fault);
        TransitionCaptureTo(CameraCaptureState.Faulted, fault);
        if (State != InputDeviceState.Disposed)
            SetFault(fault);
    }
}
