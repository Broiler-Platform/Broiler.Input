// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           2
// Human-reviewed:   0/3
// IP risk:          Low
// Security risk:    High
// Criteria:         2/2
// Resource impact:  1/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Threading;

namespace Broiler.Input.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=1E7A86
// Hairs-Falsified-If: Interlocked.Exchange on _disposed fails to ensure _dispose executes at most once across concurrent Dispose() calls.
// Hairs-Human:        PENDING
public sealed class WindowsInputMessageSubscription : IDisposable
{
    private readonly Action _dispose;
    private int _disposed;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=57FBCC
    // Hairs-Human:        PENDING
    internal WindowsInputMessageSubscription(Action dispose) => _dispose = dispose ?? throw new ArgumentNullException(nameof(dispose));

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=731B13
    // Hairs-Falsified-If: Non-atomic _disposed transition allows _dispose() to be invoked multiple times under concurrent Dispose() calls.
    // Hairs-Human:        PENDING
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 0)
            _dispose();
    }
}
