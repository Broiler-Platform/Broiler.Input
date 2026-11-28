// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   7
// Annotated:        7/7
// Exempt:           4
// Human-reviewed:   0/7
// IP risk:          Low
// Security risk:    High
// Criteria:         5/5
// Resource impact:  2/10 max
// Unverified:       7
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Threading;

namespace Broiler.Input.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=84E662
// Hairs-Falsified-If: Concurrent Dispose() and AddSink() race on unsynchronized _disposed field allowing sinks to be added after disposal or double unsubscription.
// Hairs-Human:        PENDING
public sealed class WindowsInputMessageDispatcher : IDisposable
{
    private readonly IWindowsInputHost _host;
    private readonly Lock _gate = new();
    private readonly List<IWindowsInputMessageSink> _sinks = [];
    private bool _disposed;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=714C13
    // Hairs-Human:        PENDING
    public WindowsInputMessageDispatcher(IWindowsInputHost host)
    {
        _host = host ?? throw new ArgumentNullException(nameof(host));
        _host.MessageReceived += OnMessageReceived;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=EBDDD3
    // Hairs-Falsified-If: ThrowIfDisposed() executes outside lock (_gate), allowing a sink to be added after Dispose() clears _sinks.
    // Hairs-Human:        PENDING
    public WindowsInputMessageSubscription AddSink(IWindowsInputMessageSink sink)
    {
        ArgumentNullException.ThrowIfNull(sink);
        ThrowIfDisposed();

        lock (_gate)
            _sinks.Add(sink);

        return new WindowsInputMessageSubscription(() => RemoveSink(sink));
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=AD041E
    // Hairs-Falsified-If: Unsynchronized _disposed check-then-set outside lock (_gate) allows concurrent Dispose() calls to race on host unsubscription and sink cleanup.
    // Hairs-Human:        PENDING
    public void Dispose()
    {
        if (_disposed)
            return;

        _host.MessageReceived -= OnMessageReceived;
        lock (_gate)
            _sinks.Clear();

        _disposed = true;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=6B18A4
    // Hairs-Falsified-If: Locking _gate only for array snapshot allows a concurrently removed or disposed sink in the snapshot to still receive ProcessMessage calls.
    // Hairs-Human:        PENDING
    private void OnMessageReceived(WindowsInputMessage message)
    {
        IWindowsInputMessageSink[] snapshot;
        lock (_gate)
            snapshot = [.. _sinks];

        foreach (IWindowsInputMessageSink sink in snapshot)
        {
            if (sink.ProcessMessage(message))
                return;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=5CB3BA
    // Hairs-Falsified-If: Lock (_gate) fails to synchronize _sinks removal against concurrent AddSink, OnMessageReceived, or Dispose calls.
    // Hairs-Human:        PENDING
    private void RemoveSink(IWindowsInputMessageSink sink)
    {
        lock (_gate)
            _sinks.Remove(sink);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=F4C3EB
    // Hairs-Human:        PENDING
    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(GetType().FullName);
    }
}
