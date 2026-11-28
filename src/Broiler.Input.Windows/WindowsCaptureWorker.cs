// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   17
// Annotated:        17/17
// Exempt:           15
// Human-reviewed:   0/17
// IP risk:          Low
// Security risk:    High
// Criteria:         12/12
// Resource impact:  4/10 max
// Unverified:       17
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Broiler.Input.Windows;

// Native capture never waits for consumers. The delivery thread owns callbacks;
// stop waits for both threads, except for the callback currently requesting stop.
// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; CS=7; CL=5; Fingerprint=AFA412
// Hairs-Falsified-If: Thread synchronization via _gate, lifecycle TaskCompletionSources, or shutdown/disposal waiting deadlocks, leaks queued IDisposable items, or races between capture and delivery threads.
// Hairs-Human:        PENDING
internal sealed class WindowsCaptureWorker<T>(string name, InputDeliveryOptions options,
    Action capture, Action interrupt, Action<T> deliver, Func<Exception, Exception> translateFailure,
    Action<Exception> captureFailed, Action<Exception> callbackFailed, Action statisticsChanged)
    : IDisposable, IAsyncDisposable where T : class, IDisposable
{
    private readonly object _gate = new();
    private readonly Queue<T> _queue = new();
    private Thread? _deliveryThread;
    private TaskCompletionSource _started = NewCompletion();
    private TaskCompletionSource _captureEnded = Completed();
    private TaskCompletionSource _deliveryEnded = Completed();
    private Task _interrupt = Task.CompletedTask;
    private Exception? _failure;
    private bool _stopRequested = true;
    private bool _deliveryEnabled;
    private bool _disposed;
    private long _enqueued;
    private long _delivered;
    private long _droppedNewest;
    private long _droppedOldest;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=7; CL=5; Fingerprint=B0CBFB
    // Hairs-Falsified-If: Reading _stopRequested without acquiring _gate or deadlocking on _gate returns stale stop state.
    // Hairs-Human:        PENDING
    public bool IsStopRequested
    {
        get { lock (_gate) return _stopRequested; }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=7; CL=5; Fingerprint=60A7FC
    // Hairs-Falsified-If: Snapshot of queue counters and _queue.Count is taken without _gate or reads inconsistent values across threads.
    // Hairs-Human:        PENDING
    public InputDeliveryMetrics Metrics
    {
        get
        {
            lock (_gate)
                return new(_enqueued, _delivered, _droppedNewest, _droppedOldest, _queue.Count);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; CS=7; CL=5; Fingerprint=D58821
    // Hairs-Falsified-If: Starting threads under _gate leaves threads or session state inconsistent if StartAsync throws, cancels, or races with StopAsync/Dispose.
    // Hairs-Human:        PENDING
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Task started;
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_captureEnded.Task.IsCompleted && _deliveryEnded.Task.IsCompleted && _interrupt.IsCompleted)
            {
                _started = NewCompletion();
                _captureEnded = NewCompletion();
                _deliveryEnded = NewCompletion();
                _interrupt = Task.CompletedTask;
                _failure = null;
                _stopRequested = false;
                _deliveryEnabled = false;
                _enqueued = _delivered = _droppedNewest = _droppedOldest = 0;
                _deliveryThread = new Thread(RunDelivery) { IsBackground = true, Name = name + ".Delivery" };
                _deliveryThread.Start();
                new Thread(RunCapture) { IsBackground = true, Name = name }.Start();
            }
            else if (_stopRequested || _captureEnded.Task.IsCompleted)
            {
                throw new InvalidOperationException("The previous capture session is still shutting down.");
            }

            started = _started.Task;
        }

        try
        {
            await started.WaitAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            await StopAsync(CancellationToken.None).ConfigureAwait(false);
            throw;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=23D5FE
    // Hairs-Human:        PENDING
    public void SignalStarted() => _started.TrySetResult();

    // The device enables callbacks only after publishing its Running state.
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=7; CL=5; Fingerprint=FD97FD
    // Hairs-Falsified-If: Enabling delivery without holding _gate or omitting Monitor.PulseAll leaves the delivery thread blocked indefinitely.
    // Hairs-Human:        PENDING
    public void EnableDelivery()
    {
        lock (_gate)
        {
            _deliveryEnabled = true;
            Monitor.PulseAll(_gate);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=7; CL=5; Fingerprint=D7BD44
    // Hairs-Falsified-If: Dropped, rejected, or post-stop items are not disposed under _gate or queue overflow/pulse logic loses items or leaks disposed/undisposed state.
    // Hairs-Human:        PENDING
    public bool TryEnqueue(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        lock (_gate)
        {
            if (_stopRequested)
            {
                item.Dispose();
                return false;
            }

            if (_queue.Count >= options.Capacity)
            {
                switch (options.OverflowPolicy)
                {
                    case InputDeliveryOverflowPolicy.DropNewest:
                        _droppedNewest++;
                        item.Dispose();
                        return false;
                    case InputDeliveryOverflowPolicy.DropOldest:
                        _queue.Dequeue().Dispose();
                        _droppedOldest++;
                        break;
                    case InputDeliveryOverflowPolicy.KeepLatest:
                        _droppedOldest += _queue.Count;
                        ClearQueue();
                        break;
                    case InputDeliveryOverflowPolicy.Fail:
                        item.Dispose();
                        throw new InvalidOperationException("The capture delivery queue is full.");
                    default:
                        item.Dispose();
                        throw new ArgumentOutOfRangeException(nameof(options.OverflowPolicy));
                }
            }

            _queue.Enqueue(item);
            _enqueued++;
            Monitor.PulseAll(_gate);
            return true;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=7; CL=5; Fingerprint=AB4DA4
    // Hairs-Falsified-If: Calling StopAsync from _deliveryThread deadlocks on _deliveryEnded or _stopRequested/interrupt fails to unblock capture and delivery threads.
    // Hairs-Human:        PENDING
    public ValueTask StopAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_gate)
        {
            if (!_stopRequested)
            {
                _stopRequested = true;
                ClearQueue();
                // Native interruption can block (e.g. Source Reader Flush). Keep
                // it off the caller and include it in the shutdown completion.
                if (!_captureEnded.Task.IsCompleted)
                    _interrupt = Task.Run(interrupt);
                Monitor.PulseAll(_gate);
            }

            Task delivery = Thread.CurrentThread == _deliveryThread
                ? Task.CompletedTask : _deliveryEnded.Task;
            return new ValueTask(Task.WhenAll(_captureEnded.Task, _interrupt, delivery).WaitAsync(cancellationToken));
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=7; CL=5; Fingerprint=EF07A3
    // Hairs-Falsified-If: Dispose deadlocks while synchronously waiting for StopAsync or fails to mark _disposed under _gate before shutting down threads.
    // Hairs-Human:        PENDING
    public void Dispose()
    {
        lock (_gate) _disposed = true;
        StopAsync(CancellationToken.None).GetAwaiter().GetResult();
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=7; CL=5; Fingerprint=1E4225
    // Hairs-Falsified-If: DisposeAsync fails to set _disposed under _gate before delegating to StopAsync or leaves worker threads running.
    // Hairs-Human:        PENDING
    public ValueTask DisposeAsync()
    {
        lock (_gate) _disposed = true;
        return StopAsync(CancellationToken.None);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=7; CL=5; Fingerprint=E9DDFE
    // Hairs-Falsified-If: RunCapture exits without setting _captureEnded and pulsing _gate under _gate, or fails to clear queued items on failure.
    // Hairs-Human:        PENDING
    private void RunCapture()
    {
        Exception? failure = null;
        try
        {
            capture();
        }
        catch (Exception exception)
        {
            failure = translateFailure(exception);
        }
        finally
        {
            lock (_gate)
            {
                if (failure is not null)
                {
                    if (!_started.TrySetException(failure) && !_stopRequested)
                        _failure = failure;
                    ClearQueue();
                }
                else
                {
                    _started.TrySetException(new InvalidOperationException("Capture ended before startup completed."));
                }

                // Fault callbacks can safely stop/dispose: native cleanup has finished.
                _captureEnded.TrySetResult();
                Monitor.PulseAll(_gate);
            }
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=7; CL=5; Fingerprint=D1E5A6
    // Hairs-Falsified-If: Monitor.Wait loop misses wakeup conditions, leaks dequeued items when deliver throws, or exits without setting _deliveryEnded.
    // Hairs-Human:        PENDING
    private void RunDelivery()
    {
        try
        {
            while (true)
            {
                T? item = null;
                Exception? failure;
                lock (_gate)
                {
                    while (!_stopRequested &&
                        !(_deliveryEnabled && (_failure is not null || _queue.Count > 0)) &&
                        !(_captureEnded.Task.IsCompleted && _failure is null && _queue.Count == 0))
                        Monitor.Wait(_gate);

                    if (_stopRequested)
                        return;

                    failure = _failure;
                    if (failure is null && !_queue.TryDequeue(out item))
                        return;
                }

                if (failure is not null)
                {
                    InvokeSafely(() => captureFailed(failure));
                    return;
                }

                try
                {
                    deliver(item!);
                    lock (_gate) _delivered++;
                }
                catch (Exception exception)
                {
                    item!.Dispose();
                    ReportCallbackFailure(exception);
                }

                InvokeSafely(statisticsChanged);
            }
        }
        finally
        {
            lock (_gate) ClearQueue();
            InvokeSafely(statisticsChanged);
            _deliveryEnded.TrySetResult();
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=3DFA52
    // Hairs-Human:        PENDING
    private void InvokeSafely(Action callback)
    {
        try { callback(); }
        catch (Exception exception) { ReportCallbackFailure(exception); }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=FBA4EC
    // Hairs-Human:        PENDING
    private void ReportCallbackFailure(Exception exception)
    {
        try { callbackFailed(exception); }
        catch (Exception) { /* A diagnostic sink must not terminate a background thread. */ }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=7; CL=5; Fingerprint=02F47A
    // Hairs-Falsified-If: ClearQueue is invoked without holding _gate or leaves IDisposable items in _queue undisposed.
    // Hairs-Human:        PENDING
    private void ClearQueue()
    {
        while (_queue.TryDequeue(out T? item))
            item.Dispose();
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=5F80E8
    // Hairs-Human:        PENDING
    private static TaskCompletionSource NewCompletion() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=AA8E46
    // Hairs-Human:        PENDING
    private static TaskCompletionSource Completed()
    {
        TaskCompletionSource completion = NewCompletion();
        completion.SetResult();
        return completion;
    }
}
