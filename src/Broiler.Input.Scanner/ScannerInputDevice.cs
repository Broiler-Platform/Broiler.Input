// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   14
// Annotated:        14/14
// Exempt:           6
// Human-reviewed:   0/14
// IP risk:          Low
// Security risk:    High
// Criteria:         3/3
// Resource impact:  2/10 max
// Unverified:       14
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Threading;

namespace Broiler.Input.Scanner;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=9; CL=2; Fingerprint=35536D
// Hairs-Falsified-If: CaptureStatistics reads or writes _captureStatistics outside _statisticsGate, or TransitionCaptureTo mutates _captureState and LastFaultCode concurrently without synchronization causing torn state or duplicate transitions.
// Hairs-Human:        PENDING
public abstract class ScannerInputDevice : InputDevice
{
    private ScannerCaptureState _captureState = ScannerCaptureState.Stopped;
    private ScannerCaptureStatistics _captureStatistics;
    private readonly Lock _statisticsGate = new();

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=FAC55B
    // Hairs-Human:        PENDING
    protected ScannerInputDevice(InputDeviceDescriptor descriptor, IInputClock? clock = null,
        IInputDiagnosticSink? diagnostics = null) : base(descriptor, clock, diagnostics)
    {
        if (descriptor.Kind != InputKind.Scanner)
            throw new ArgumentException("Scanner devices require a scanner descriptor.", nameof(descriptor));
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=B7B0BE
    // Hairs-Human:        PENDING
    public event Action<ScannerPageReadyEvent>? PageReady;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=7495A0
    // Hairs-Human:        PENDING
    public event Action<ScannerCaptureStateChangedEvent>? CaptureStateChanged;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=F2EC47
    // Hairs-Human:        PENDING
    public event Action<ScannerProgressEvent>? ProgressChanged;

    public ScannerCaptureState CaptureState => _captureState;

    public ScannerFaultCode LastFaultCode { get; private set; }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=2; Fingerprint=C2FFAF
    // Hairs-Falsified-If: CaptureStatistics reads _captureStatistics without holding _statisticsGate, allowing torn reads of the multi-field struct.
    // Hairs-Human:        PENDING
    public ScannerCaptureStatistics CaptureStatistics
    {
        get { lock (_statisticsGate) return _captureStatistics; }
    }

    public ScannerFormat? NegotiatedFormat { get; private set; }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=336526
    // Hairs-Human:        PENDING
    protected void RaisePageReady(ScannerPageLease page, InputEventHeader? header = null)
    {
        ArgumentNullException.ThrowIfNull(page);
        ThrowIfDisposed();

        PageReady?.Invoke(new ScannerPageReadyEvent(header ?? NextEventHeader(page.Timestamp), page));
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=EF9D74
    // Hairs-Human:        PENDING
    protected void RaiseProgressChanged(long pageNumber, double progressFraction, long bytesTransferred,
        InputEventHeader? header = null)
    {
        ThrowIfDisposed();

        ProgressChanged?.Invoke(new ScannerProgressEvent(header ?? NextEventHeader(), pageNumber,
            progressFraction, bytesTransferred));
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=F54A10
    // Hairs-Human:        PENDING
    protected void SetNegotiatedFormat(ScannerFormat format) =>
        NegotiatedFormat = format ?? throw new ArgumentNullException(nameof(format));

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=2; Fingerprint=31BC87
    // Hairs-Falsified-If: SetCaptureStatistics writes _captureStatistics without holding _statisticsGate, causing a data race or torn struct write with concurrent CaptureStatistics reads.
    // Hairs-Human:        PENDING
    protected void SetCaptureStatistics(ScannerCaptureStatistics statistics)
    {
        lock (_statisticsGate) _captureStatistics = statistics;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=7D5A55
    // Hairs-Human:        PENDING
    protected void TransitionCaptureTo(ScannerCaptureState state, InputFault? fault = null,
        ScannerFaultCode faultCode = ScannerFaultCode.None)
    {
        if (_captureState == state)
            return;

        ScannerCaptureState previous = _captureState;
        _captureState = state;
        LastFaultCode = faultCode;

        CaptureStateChanged?.Invoke(new ScannerCaptureStateChangedEvent(previous, state, Clock.GetTimestamp(),
            fault, faultCode));
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=BF61FB
    // Hairs-Human:        PENDING
    protected void MarkCaptureCompleted() => TransitionCaptureTo(ScannerCaptureState.Completed);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=E50964
    // Hairs-Human:        PENDING
    protected void MarkCaptureInvalidated(InputFault fault, ScannerFaultCode faultCode = ScannerFaultCode.None)
    {
        ArgumentNullException.ThrowIfNull(fault);
        TransitionCaptureTo(ScannerCaptureState.Invalidated, fault, faultCode);
        if (State != InputDeviceState.Disposed)
            MarkUnavailable(fault);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=A5B961
    // Hairs-Human:        PENDING
    protected void MarkCaptureFaulted(InputFault fault, ScannerFaultCode faultCode = ScannerFaultCode.None)
    {
        ArgumentNullException.ThrowIfNull(fault);
        TransitionCaptureTo(ScannerCaptureState.Faulted, fault, faultCode);
        if (State != InputDeviceState.Disposed)
            SetFault(fault);
    }
}
