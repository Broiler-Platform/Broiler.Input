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
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  2/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Collections.Generic;

namespace Broiler.Input.Linux;

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=456781
// Hairs-Human:        PENDING
public sealed record LinuxInputDependencyReport(IReadOnlyList<LinuxInputNativeLibraryStatus> NativeLibraries,
    LinuxEventDeviceAccessStatus EventDevices);

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=088805
// Hairs-Human:        PENDING
public static class LinuxInputDependencies
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=2; Fingerprint=C5394E
    // Hairs-Human:        PENDING
    public static LinuxInputDependencyReport CheckBaseline(string inputDirectory = LinuxEventDeviceAccessProbe.DefaultInputDirectory) => 
        new(LinuxInputNativeLibraryProbe.CheckBaseline(), LinuxEventDeviceAccessProbe.CheckEventDeviceAccess(inputDirectory));
}
