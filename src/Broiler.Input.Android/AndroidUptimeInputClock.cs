// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   6
// Annotated:        6/6
// Exempt:           3
// Human-reviewed:   0/6
// IP risk:          Low
// Security risk:    High
// Criteria:         3/3
// Resource impact:  1/10 max
// Unverified:       6
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Threading;

namespace Broiler.Input.Android;

/// <summary>
/// An <see cref="IInputClock"/> over Android's <c>SystemClock.uptimeMillis()</c>, which is the
/// timebase every <c>MotionEvent</c> and <c>KeyEvent</c> timestamp already uses.
/// </summary>
/// <remarks>
/// Using the event's own timebase keeps the delivered <see cref="InputTimestamp"/> comparable with
/// the platform timestamps, rather than re-stamping events with an unrelated stopwatch reading at
/// the moment the managed code happens to observe them. The host supplies the current reading,
/// because only it can call the Android API; until it does, the clock reports the last event time
/// it saw.
/// </remarks>
// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=70D75D
// Hairs-Falsified-If: Concurrent calls to Observe or GetTimestamp access _lastObservedUptimeMilliseconds without Interlocked synchronization or allow non-monotonic overwrites.
// Hairs-Human:        PENDING
public sealed class AndroidUptimeInputClock : IInputClock
{
    /// <summary>Android reports uptime in milliseconds, so one tick is a millisecond.</summary>
    public const long TicksPerSecond = 1000;

    /// <summary>Identifies the timebase on every <see cref="InputTimestamp"/> this clock produces.</summary>
    public const string ClockName = "Android.SystemClock.uptimeMillis";

    private long _lastObservedUptimeMilliseconds;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=62396E
    // Hairs-Human:        PENDING
    public string Name => ClockName;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=3073BA
    // Hairs-Human:        PENDING
    public long Frequency => TicksPerSecond;

    /// <summary>
    /// Records the most recent uptime reading. Providers call this as events arrive so a
    /// device-generated timestamp (a synthesized cancellation, say) is not older than the last real
    /// event.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=325496
    // Hairs-Falsified-If: The CompareExchange loop in Observe updates _lastObservedUptimeMilliseconds non-atomically, uses a stale comparand, or permits a smaller timestamp to overwrite a larger one.
    // Hairs-Human:        PENDING
    public void Observe(long uptimeMilliseconds)
    {
        long current = Interlocked.Read(ref _lastObservedUptimeMilliseconds);
        while (uptimeMilliseconds > current)
        {
            long previous = Interlocked.CompareExchange(ref _lastObservedUptimeMilliseconds, uptimeMilliseconds, current);
            if (previous == current)
                return;

            current = previous;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=91B6DE
    // Hairs-Falsified-If: GetTimestamp reads _lastObservedUptimeMilliseconds without Interlocked.Read, risking torn 64-bit reads or stale values under concurrent Observe calls.
    // Hairs-Human:        PENDING
    public InputTimestamp GetTimestamp() =>
        FromUptimeMilliseconds(Interlocked.Read(ref _lastObservedUptimeMilliseconds));

    /// <summary>Builds an <see cref="InputTimestamp"/> from an Android uptime reading.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=7DF721
    // Hairs-Human:        PENDING
    public static InputTimestamp FromUptimeMilliseconds(long uptimeMilliseconds) =>
        new(uptimeMilliseconds, TicksPerSecond, ClockName);
}
