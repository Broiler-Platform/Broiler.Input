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
// Resource impact:  1/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using static Broiler.Native.Windows.PerformanceCounterNative;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Broiler.Input.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=FC8CCC
// Hairs-Falsified-If: QueryPerformanceFrequency fallback or QueryPerformanceCounter failure produces invalid ticks or zero/negative frequency.
// Hairs-Human:        PENDING
[SupportedOSPlatform("windows")]
public sealed partial class WindowsInputClock : IInputClock
{
    public static WindowsInputClock Shared { get; } = new();

    private readonly long _frequency;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=DF2F10
    // Hairs-Falsified-If: _frequency can be zero or negative when QueryPerformanceFrequency returns true with a non-positive value or fails.
    // Hairs-Human:        PENDING
    private WindowsInputClock()
    {
        if (!QueryPerformanceFrequency(out long frequency) || frequency <= 0)
            frequency = Stopwatch.Frequency;

        _frequency = frequency;
    }

    public string Name => "Windows.QueryPerformanceCounter";

    public long Frequency => _frequency;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=C740D4
    // Hairs-Falsified-If: GetTimestamp pairs QPC ticks with Stopwatch.Frequency or fails to fall back to Stopwatch.GetTimestamp when QueryPerformanceCounter returns false.
    // Hairs-Human:        PENDING
    public InputTimestamp GetTimestamp()
    {
        if (QueryPerformanceCounter(out long ticks))
            return new InputTimestamp(ticks, _frequency, Name);

        return new InputTimestamp(Stopwatch.GetTimestamp(), Stopwatch.Frequency, StopwatchInputClock.Shared.Name);
    }

}
