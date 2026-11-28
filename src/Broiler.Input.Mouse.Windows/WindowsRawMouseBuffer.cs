// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   7
// Annotated:        7/7
// Exempt:           6
// Human-reviewed:   0/7
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       7
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using Broiler.Input.Windows;

namespace Broiler.Input.Mouse.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=941A59
// Hairs-Human:        PENDING
public sealed class WindowsRawMouseBuffer
{
    private readonly Queue<WindowsRawMouseBufferedEvent> _queue = new();
    private readonly int _capacity;
    private long _acceptedCount;
    private long _dequeuedCount;
    private long _coalescedCount;
    private long _droppedCount;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=347BBB
    // Hairs-Human:        PENDING
    public WindowsRawMouseBuffer(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Raw mouse buffer capacity must be positive.");

        _capacity = capacity;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=EBCC7C
    // Hairs-Human:        PENDING
    public WindowsRawMouseBufferMetrics Metrics => new(_acceptedCount, _dequeuedCount, _coalescedCount, _droppedCount, _queue.Count);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=000CFB
    // Hairs-Human:        PENDING
    public void Enqueue(WindowsRawMouseReport report)
    {
        WindowsRawMouseBufferedEvent inputEvent = new(report.Device, report.Timestamp, report.DeltaX, report.DeltaY,
            report.ButtonFlags, report.ButtonData, report.IsAbsolute);

        _acceptedCount++;

        if (CanCoalesce(inputEvent) && TryCoalesceTail(inputEvent))
            return;

        if (_queue.Count == _capacity)
        {
            _queue.Dequeue();
            _droppedCount++;
        }

        _queue.Enqueue(inputEvent);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6A4FFD
    // Hairs-Human:        PENDING
    public bool TryDequeue(out WindowsRawMouseBufferedEvent inputEvent)
    {
        if (_queue.Count == 0)
        {
            inputEvent = default;
            return false;
        }

        inputEvent = _queue.Dequeue();
        _dequeuedCount++;
        return true;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=4157F1
    // Hairs-Human:        PENDING
    private static bool CanCoalesce(WindowsRawMouseBufferedEvent inputEvent) =>
        inputEvent.ButtonFlags == 0 && inputEvent.ButtonData == 0 && !inputEvent.IsAbsolute;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=AD8B63
    // Hairs-Human:        PENDING
    private bool TryCoalesceTail(WindowsRawMouseBufferedEvent inputEvent)
    {
        if (_queue.Count == 0)
            return false;

        WindowsRawMouseBufferedEvent[] snapshot = [.. _queue];
        WindowsRawMouseBufferedEvent tail = snapshot[^1];
        
        if (tail.Device != inputEvent.Device || !CanCoalesce(tail))
            return false;

        snapshot[^1] = tail with
        {
            Timestamp = inputEvent.Timestamp,
            DeltaX = tail.DeltaX + inputEvent.DeltaX,
            DeltaY = tail.DeltaY + inputEvent.DeltaY,
        };

        _queue.Clear();
        foreach (WindowsRawMouseBufferedEvent item in snapshot)
            _queue.Enqueue(item);

        _coalescedCount++;
        return true;
    }
}
