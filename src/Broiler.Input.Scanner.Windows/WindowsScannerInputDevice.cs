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

using Broiler.Input.Windows;
using System;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;

namespace Broiler.Input.Scanner.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; Fingerprint=43AD4B
// Hairs-Falsified-If: If _captureSession is not disposed on both DisposeAsync and Dispose(true) or if StartAsync/CloseAsync leaves the capture session running after failure or disposal.
// Hairs-Human:        PENDING
[SupportedOSPlatform("windows")]
public sealed class WindowsScannerInputDevice : ScannerInputDevice
{
    private readonly WindowsScannerCaptureSession _captureSession;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=291227
    // Hairs-Human:        PENDING
    public WindowsScannerInputDevice(
        InputDeviceDescriptor descriptor,
        ScannerOpenOptions options,
        IInputClock? clock = null,
        IInputDiagnosticSink? diagnostics = null)
        : base(descriptor, clock ?? WindowsInputClock.Shared, diagnostics)
    {
        _captureSession = new WindowsScannerCaptureSession(
            descriptor,
            options ?? throw new ArgumentNullException(nameof(options)),
            RaiseCapturedPage,
            HandleCaptureFault,
            SetNegotiatedFormat,
            SetCaptureStatistics,
            (pageNumber, fraction, bytes) => RaiseProgressChanged(pageNumber, fraction, bytes),
            MarkCaptureCompleted,
            clock ?? WindowsInputClock.Shared,
            diagnostics);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=F59ADD
    // Hairs-Human:        PENDING
    public override async ValueTask StartAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ThrowIfDisposed();

        if (State == InputDeviceState.Running)
            return;

        if (State is InputDeviceState.Discovered or InputDeviceState.Closed)
            throw new InvalidOperationException("The input device must be open before it can be started.");

        TransitionCaptureTo(ScannerCaptureState.Starting);

        try
        {
            await _captureSession.StartAsync(cancellationToken).ConfigureAwait(false);
            await base.StartAsync(cancellationToken).ConfigureAwait(false);
            TransitionCaptureTo(ScannerCaptureState.Scanning);
            _captureSession.EnableDelivery();
        }
        catch (InputScannerException exception)
        {
            InputFault fault = exception.Fault;

            if (fault.Category == InputErrorCategory.DeviceRemoved)
                MarkCaptureInvalidated(fault, exception.FaultCode);
            else
                MarkCaptureFaulted(fault, exception.FaultCode);

            throw;
        }
        catch (OperationCanceledException)
        {
            await _captureSession.StopAsync(CancellationToken.None).ConfigureAwait(false);
            TransitionCaptureTo(ScannerCaptureState.Stopped);
            throw;
        }
        catch
        {
            await _captureSession.StopAsync(CancellationToken.None).ConfigureAwait(false);
            throw;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=AFCEEC
    // Hairs-Human:        PENDING
    public override async ValueTask StopAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ThrowIfDisposed();

        if (State != InputDeviceState.Running && CaptureState != ScannerCaptureState.Scanning)
            return;

        TransitionCaptureTo(ScannerCaptureState.Stopping);
        await _captureSession.StopAsync(cancellationToken).ConfigureAwait(false);
        await base.StopAsync(cancellationToken).ConfigureAwait(false);
        TransitionCaptureTo(ScannerCaptureState.Stopped);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=A7C152
    // Hairs-Human:        PENDING
    public override async ValueTask CloseAsync(CancellationToken cancellationToken = default)
    {
        await _captureSession.StopAsync(cancellationToken).ConfigureAwait(false);
        await base.CloseAsync(cancellationToken).ConfigureAwait(false);
        TransitionCaptureTo(ScannerCaptureState.Stopped);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=DB4BB9
    // Hairs-Falsified-If: If _captureSession.DisposeAsync() is skipped or base.Dispose(true) is omitted, leaving capture worker threads or WIA COM resources unreleased.
    // Hairs-Human:        PENDING
    public override async ValueTask DisposeAsync()
    {
        await _captureSession.DisposeAsync().ConfigureAwait(false);
        base.Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=E6EAFC
    // Hairs-Falsified-If: If disposing is true and _captureSession.Dispose() is not invoked before base.Dispose(disposing), leaking capture session resources.
    // Hairs-Human:        PENDING
    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _captureSession.Dispose();

        base.Dispose(disposing);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=CB93E2
    // Hairs-Human:        PENDING
    private void RaiseCapturedPage(ScannerPageLease page)
    {
        if (State == InputDeviceState.Running)
            RaisePageReady(page);
        else
            page.Dispose();
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=495F90
    // Hairs-Human:        PENDING
    private void HandleCaptureFault(InputFault fault, ScannerFaultCode faultCode)
    {
        if (fault.Category == InputErrorCategory.DeviceRemoved)
            MarkCaptureInvalidated(fault, faultCode);
        else
            MarkCaptureFaulted(fault, faultCode);
    }
}
