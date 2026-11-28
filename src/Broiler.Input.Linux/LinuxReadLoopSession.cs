// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           4
// Human-reviewed:   0/3
// IP risk:          Low
// Security risk:    High
// Criteria:         3/3
// Resource impact:  4/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Threading;
using System.Threading.Tasks;

namespace Broiler.Input.Linux;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; CS=7; CL=5; Fingerprint=3B8A05
// Hairs-Falsified-If: Concurrent Start and StopAsync calls race on _task or _cancellation, _cancellation is disposed while accessed, or StopAsync deadlocks when invoked from inside the read loop thread.
// Hairs-Human:        PENDING
internal sealed class LinuxReadLoopSession
{
    [ThreadStatic] private static LinuxReadLoopSession? _executing;
    private readonly Lock _gate = new();
    private CancellationTokenSource? _cancellation;
    private Task _task = Task.CompletedTask;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; CS=7; CL=5; Fingerprint=A54C22
    // Hairs-Falsified-If: _gate fails to prevent concurrent Start calls from overwriting _task or _cancellation, or cancellation.Dispose() runs while run(cancellation.Token) or StopAsync still uses it.
    // Hairs-Human:        PENDING
    public void Start(Action<CancellationToken> run, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_gate)
        {
            if (!_task.IsCompleted)
                throw new InvalidOperationException("The previous evdev read loop is still running.");

            CancellationTokenSource cancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            _cancellation = cancellation;
            // Capture a local source: stopping must not null the token before this starts.
            _task = Task.Run(() =>
            {
                _executing = this;
                try { run(cancellation.Token); }
                finally
                {
                    _executing = null;
                    lock (_gate)
                    {
                        _cancellation = null;
                        cancellation.Dispose();
                    }
                }
            }, CancellationToken.None);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=7; CL=5; Fingerprint=B3E7B1
    // Hairs-Falsified-If: _cancellation?.Cancel() is invoked after disposal or _executing == this fails to detect reentrant StopAsync from the loop thread, causing a deadlock.
    // Hairs-Human:        PENDING
    public ValueTask StopAsync()
    {
        lock (_gate)
        {
            _cancellation?.Cancel();
            return _executing == this ? ValueTask.CompletedTask : new ValueTask(_task);
        }
    }
}
