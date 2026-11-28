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

namespace Broiler.Input.Scanner;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=8; CL=3; Fingerprint=F2F8BC
// Hairs-Falsified-If: TryAcquireLatest, OnPageReady, or Dispose accesses _latestPage or _disposed outside _gate, leaking an undisposed ScannerPageLease or leaving PageReady subscribed after Dispose().
// Hairs-Human:        PENDING
public sealed class ScannerPreviewAdapter : IDisposable
{
    private readonly Lock _gate = new();
    private readonly ScannerInputDevice _device;
    private ScannerPageLease? _latestPage;
    private bool _disposed;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=8; CL=3; Fingerprint=90F9F4
    // Hairs-Human:        PENDING
    public ScannerPreviewAdapter(ScannerInputDevice device)
    {
        _device = device ?? throw new ArgumentNullException(nameof(device));
        _device.PageReady += OnPageReady;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=8; CL=3; Fingerprint=8FF0C2
    // Hairs-Falsified-If: TryAcquireLatest reads or clears _latestPage without holding _gate, allowing two callers to acquire the same lease or racing with OnPageReady disposal.
    // Hairs-Human:        PENDING
    public bool TryAcquireLatest(out ScannerPageLease? page)
    {
        lock (_gate)
        {
            page = _latestPage;
            _latestPage = null;
            return page is not null;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=8; CL=3; Fingerprint=E2D9B8
    // Hairs-Falsified-If: Dispose() fails to unsubscribe OnPageReady under _gate or fails to dispose a pending _latestPage, leaking the lease or allowing post-disposal retention.
    // Hairs-Human:        PENDING
    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed)
                return;

            _disposed = true;
            _device.PageReady -= OnPageReady;
            _latestPage?.Dispose();
            _latestPage = null;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=8; CL=3; Fingerprint=662928
    // Hairs-Falsified-If: OnPageReady retains inputEvent.Page when _disposed is true or overwrites _latestPage without disposing the superseded ScannerPageLease under _gate.
    // Hairs-Human:        PENDING
    private void OnPageReady(ScannerPageReadyEvent inputEvent)
    {
        lock (_gate)
        {
            // Unsubscription cannot recall a delegate already being invoked.
            if (_disposed)
            {
                inputEvent.Page.Dispose();
                return;
            }

            _latestPage?.Dispose();
            _latestPage = inputEvent.Page;
        }
    }
}
