// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   9
// Annotated:        9/9
// Exempt:           1
// Human-reviewed:   0/9
// IP risk:          Low
// Security risk:    High
// Criteria:         3/3
// Resource impact:  4/10 max
// Unverified:       9
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;
using Broiler.Input.Windows;

namespace Broiler.Input.Microphone.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=44CD5C
// Hairs-Falsified-If: If concurrent StartAsync, StopAsync, CloseAsync, or Dispose calls race on State or _captureSession lifecycle, or if DisposeAsync fails to suppress finalization and complete cleanup.
// Hairs-Human:        PENDING
[SupportedOSPlatform("windows")]
public sealed class WindowsMicrophoneInputDevice : MicrophoneInputDevice
{
    private readonly WindowsMicrophoneCaptureSession _captureSession;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=48057C
    // Hairs-Human:        PENDING
    public WindowsMicrophoneInputDevice(InputDeviceDescriptor descriptor, MicrophoneOpenOptions options, IInputClock? clock = null,
        IInputDiagnosticSink? diagnostics = null) : base(descriptor, clock ?? WindowsInputClock.Shared, diagnostics)
    {
        _captureSession = new WindowsMicrophoneCaptureSession(descriptor, options ?? throw new ArgumentNullException(nameof(options)), RaiseCapturedBuffer, HandleCaptureFault,
            SetCaptureStatistics, clock ?? WindowsInputClock.Shared, diagnostics);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=EE0A0F
    // Hairs-Human:        PENDING
    public override async ValueTask StartAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ThrowIfDisposed();
        
        if (State == InputDeviceState.Running)
            return;
        
        if (State is InputDeviceState.Discovered or InputDeviceState.Closed)
            throw new InvalidOperationException("The input device must be open before it can be started.");

        TransitionCaptureTo(MicrophoneCaptureState.Starting);
        
        try
        {
            await _captureSession.StartAsync(cancellationToken).ConfigureAwait(false);
            await base.StartAsync(cancellationToken).ConfigureAwait(false);
            TransitionCaptureTo(MicrophoneCaptureState.Running);
            _captureSession.EnableDelivery();
        }
        catch (InputMicrophoneException exception)
        {
            InputFault fault = exception.Fault;
            
            if (fault.Category == InputErrorCategory.DeviceRemoved)
                MarkCaptureInvalidated(fault);
            else
                MarkCaptureFaulted(fault);
            
            throw;
        }
        catch (OperationCanceledException)
        {
            await _captureSession.StopAsync(CancellationToken.None).ConfigureAwait(false);
            TransitionCaptureTo(MicrophoneCaptureState.Stopped);
            throw;
        }
        catch
        {
            await _captureSession.StopAsync(CancellationToken.None).ConfigureAwait(false);
            throw;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=BD2E79
    // Hairs-Human:        PENDING
    public override async ValueTask StopAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ThrowIfDisposed();
        
        if (State != InputDeviceState.Running && CaptureState != MicrophoneCaptureState.Running)
            return;

        TransitionCaptureTo(MicrophoneCaptureState.Stopping);
        await _captureSession.StopAsync(cancellationToken).ConfigureAwait(false);
        await base.StopAsync(cancellationToken).ConfigureAwait(false);
        TransitionCaptureTo(MicrophoneCaptureState.Stopped);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=AB9C87
    // Hairs-Human:        PENDING
    public override async ValueTask CloseAsync(CancellationToken cancellationToken = default)
    {
        await _captureSession.StopAsync(cancellationToken).ConfigureAwait(false);
        await base.CloseAsync(cancellationToken).ConfigureAwait(false);
        TransitionCaptureTo(MicrophoneCaptureState.Stopped);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=DB4BB9
    // Hairs-Falsified-If: If _captureSession.DisposeAsync throws before base.Dispose(true) runs, or if concurrent DisposeAsync and Dispose(bool) double-dispose underlying resources.
    // Hairs-Human:        PENDING
    public override async ValueTask DisposeAsync()
    {
        await _captureSession.DisposeAsync().ConfigureAwait(false);
        base.Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=E6EAFC
    // Hairs-Falsified-If: If _captureSession.Dispose throws preventing base.Dispose from running, or if Dispose(bool) runs concurrently with DisposeAsync.
    // Hairs-Human:        PENDING
    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _captureSession.Dispose();

        base.Dispose(disposing);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=2E3B93
    // Hairs-Human:        PENDING
    private void RaiseCapturedBuffer(MicrophoneBufferLease buffer)
    {
        if (State == InputDeviceState.Running)
            RaiseBufferReady(buffer);
        else
            buffer.Dispose();
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2BDFCF
    // Hairs-Human:        PENDING
    private void HandleCaptureFault(InputFault fault)
    {
        if (fault.Category == InputErrorCategory.DeviceRemoved)
            MarkCaptureInvalidated(fault);
        else
            MarkCaptureFaulted(fault);
    }
}
