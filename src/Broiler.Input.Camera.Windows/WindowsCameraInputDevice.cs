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
// Criteria:         4/4
// Resource impact:  4/10 max
// Unverified:       9
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.Input.Windows;
using System;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;

namespace Broiler.Input.Camera.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=6C8C5F
// Hairs-Falsified-If: Dispose or DisposeAsync or a failed StartAsync leaves _captureSession running or undisposed, or RaiseCapturedFrame races with State transitions causing a CameraFrameLease leak or use-after-dispose.
// Hairs-Human:        PENDING
[SupportedOSPlatform("windows")]
public sealed class WindowsCameraInputDevice : CameraInputDevice
{
    private readonly WindowsCameraCaptureSession _captureSession;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=459CEA
    // Hairs-Human:        PENDING
    public WindowsCameraInputDevice(InputDeviceDescriptor descriptor, CameraOpenOptions options, IInputClock? clock = null,
        IInputDiagnosticSink? diagnostics = null) : base(descriptor, clock ?? WindowsInputClock.Shared, diagnostics)
    {
        _captureSession = new WindowsCameraCaptureSession(descriptor, options ?? throw new ArgumentNullException(nameof(options)),
            RaiseCapturedFrame, HandleCaptureFault, SetNegotiatedFormat, SetCaptureStatistics,
            clock ?? WindowsInputClock.Shared, diagnostics);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=3FE7C4
    // Hairs-Falsified-If: An exception during or after base.StartAsync or a failed StopAsync rollback leaves the native capture session running or CaptureState inconsistent with State.
    // Hairs-Human:        PENDING
    public override async ValueTask StartAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ThrowIfDisposed();

        if (State == InputDeviceState.Running)
            return;

        if (State is InputDeviceState.Discovered or InputDeviceState.Closed)
            throw new InvalidOperationException("The input device must be open before it can be started.");

        TransitionCaptureTo(CameraCaptureState.Starting);

        try
        {
            await _captureSession.StartAsync(cancellationToken).ConfigureAwait(false);
            await base.StartAsync(cancellationToken).ConfigureAwait(false);
            TransitionCaptureTo(CameraCaptureState.Running);
            _captureSession.EnableDelivery();
        }
        catch (InputCameraException exception)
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
            TransitionCaptureTo(CameraCaptureState.Stopped);
            throw;
        }
        catch
        {
            await _captureSession.StopAsync(CancellationToken.None).ConfigureAwait(false);
            throw;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=2AE34A
    // Hairs-Human:        PENDING
    public override async ValueTask StopAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ThrowIfDisposed();
        
        if (State != InputDeviceState.Running && CaptureState != CameraCaptureState.Running)
            return;

        TransitionCaptureTo(CameraCaptureState.Stopping);
        await _captureSession.StopAsync(cancellationToken).ConfigureAwait(false);
        await base.StopAsync(cancellationToken).ConfigureAwait(false);
        TransitionCaptureTo(CameraCaptureState.Stopped);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=D74A2D
    // Hairs-Human:        PENDING
    public override async ValueTask CloseAsync(CancellationToken cancellationToken = default)
    {
        await _captureSession.StopAsync(cancellationToken).ConfigureAwait(false);
        await base.CloseAsync(cancellationToken).ConfigureAwait(false);
        TransitionCaptureTo(CameraCaptureState.Stopped);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=DB4BB9
    // Hairs-Falsified-If: _captureSession.DisposeAsync throws before base.Dispose or concurrent Dispose/DisposeAsync leaves native capture resources undisposed.
    // Hairs-Human:        PENDING
    public override async ValueTask DisposeAsync()
    {
        await _captureSession.DisposeAsync().ConfigureAwait(false);
        base.Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=E6EAFC
    // Hairs-Falsified-If: Dispose(bool) skips or throws during _captureSession.Dispose or double-disposes capture session resources when called concurrently with DisposeAsync.
    // Hairs-Human:        PENDING
    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _captureSession.Dispose();

        base.Dispose(disposing);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=1D2907
    // Hairs-Human:        PENDING
    private void RaiseCapturedFrame(CameraFrameLease frame)
    {
        if (State == InputDeviceState.Running)
            RaiseFrameReady(frame);
        else
            frame.Dispose();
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
