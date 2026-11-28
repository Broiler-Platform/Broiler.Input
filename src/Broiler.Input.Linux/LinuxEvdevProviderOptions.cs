// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           0
// Human-reviewed:   0/3
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Linux;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=7; CL=5; Fingerprint=580D1E
// Hairs-Human:        PENDING
public sealed record LinuxEvdevProviderOptions(string InputDirectory = LinuxEventDeviceAccessProbe.DefaultInputDirectory,
    string SysfsInputRoot = "/sys/class/input", bool AcknowledgeRawBackgroundInput = false, int PollTimeoutMilliseconds = 50)
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=7; CL=5; Fingerprint=1AA8E0
    // Hairs-Human:        PENDING
    public void ValidateRawAccess()
    {
        if (!AcknowledgeRawBackgroundInput)
            throw new InvalidOperationException("Linux evdev input reads raw keyboard and mouse events directly from event devices and requires explicit acknowledgement.");

        if (PollTimeoutMilliseconds <= 0)
            throw new ArgumentOutOfRangeException(nameof(PollTimeoutMilliseconds), "Linux evdev poll timeout must be positive.");
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=894829
    // Hairs-Human:        PENDING
    public LinuxEvdevProviderOptions Normalize() =>
        this with
        {
            InputDirectory = string.IsNullOrWhiteSpace(InputDirectory)
                ? LinuxEventDeviceAccessProbe.DefaultInputDirectory
                : InputDirectory,
            SysfsInputRoot = string.IsNullOrWhiteSpace(SysfsInputRoot)
                ? "/sys/class/input"
                : SysfsInputRoot,
            PollTimeoutMilliseconds = PollTimeoutMilliseconds <= 0 ? 50 : PollTimeoutMilliseconds,
        };
}
