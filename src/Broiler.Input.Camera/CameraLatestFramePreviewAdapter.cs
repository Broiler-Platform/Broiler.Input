// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   5
// Annotated:        5/5
// Exempt:           4
// Human-reviewed:   0/5
// IP risk:          Low
// Security risk:    High
// Criteria:         4/4
// Resource impact:  2/10 max
// Unverified:       5
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Threading;

namespace Broiler.Input.Camera;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=8; CL=3; Fingerprint=087049
// Hairs-Falsified-If: Locking _gate while calling _device.FrameReady -= OnFrameReady or _latestFrame.Dispose() deadlocks if _device raises FrameReady under an external lock, or leaks a frame if Dispose races before subscription completes.
// Hairs-Human:        PENDING
public sealed class CameraLatestFramePreviewAdapter : IDisposable
{
    private readonly Lock _gate = new();
    private readonly CameraInputDevice _device;
    private CameraFrameLease? _latestFrame;
    private bool _disposed;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=8; CL=3; Fingerprint=972A9F
    // Hairs-Human:        PENDING
    public CameraLatestFramePreviewAdapter(CameraInputDevice device)
    {
        _device = device ?? throw new ArgumentNullException(nameof(device));
        _device.FrameReady += OnFrameReady;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=8; CL=3; Fingerprint=D5EAA5
    // Hairs-Falsified-If: TryAcquireLatest returns a disposed or null-guarded lease incorrectly if _gate synchronization is bypassed, or fails to clear _latestFrame causing double-Dispose.
    // Hairs-Human:        PENDING
    public bool TryAcquireLatest(out CameraFrameLease? frame)
    {
        lock (_gate)
        {
            frame = _latestFrame;
            _latestFrame = null;
            return frame is not null;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=8; CL=3; Fingerprint=D797A6
    // Hairs-Falsified-If: Dispose() holds _gate while unsubscribing _device.FrameReady -= OnFrameReady, risking deadlock if OnFrameReady is invoked synchronously from a thread holding another lock.
    // Hairs-Human:        PENDING
    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed)
                return;

            _disposed = true;
            _device.FrameReady -= OnFrameReady;
            _latestFrame?.Dispose();
            _latestFrame = null;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=8; CL=3; Fingerprint=DA72FC
    // Hairs-Falsified-If: OnFrameReady fails to dispose inputEvent.Frame when _disposed is true or fails to dispose the superseded _latestFrame under _gate, leaking frame buffers.
    // Hairs-Human:        PENDING
    private void OnFrameReady(CameraFrameReadyEvent inputEvent)
    {
        lock (_gate)
        {
            // Unsubscription cannot recall a delegate already being invoked.
            if (_disposed)
            {
                inputEvent.Frame.Dispose();
                return;
            }

            _latestFrame?.Dispose();
            _latestFrame = inputEvent.Frame;
        }
    }
}
