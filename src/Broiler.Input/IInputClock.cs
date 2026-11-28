// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           6
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Diagnostics;

namespace Broiler.Input;

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=381A59
// Hairs-Human:        PENDING
public interface IInputClock
{
    string Name { get; }

    long Frequency { get; }

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=F7FB6B
    // Hairs-Human:        PENDING
    InputTimestamp GetTimestamp();
}

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=800B06
// Hairs-Human:        PENDING
public sealed class StopwatchInputClock : IInputClock
{
    public static StopwatchInputClock Shared { get; } = new();

    private StopwatchInputClock()
    {
    }

    public string Name => "Stopwatch";

    public long Frequency => Stopwatch.Frequency;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=AF9181
    // Hairs-Human:        PENDING
    public InputTimestamp GetTimestamp() => new(Stopwatch.GetTimestamp(), Stopwatch.Frequency, Name);
}
