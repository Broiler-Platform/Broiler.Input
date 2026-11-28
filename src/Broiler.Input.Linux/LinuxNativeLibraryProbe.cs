// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   5
// Annotated:        5/5
// Exempt:           2
// Human-reviewed:   0/5
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       5
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Broiler.Input.Linux;

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; CS=9; CL=2; Fingerprint=C0E054
// Hairs-Human:        PENDING
public sealed record LinuxInputNativeLibraryRequirement(string Id, string DisplayName,
    IReadOnlyList<string> LibraryNames, bool Required = true);

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; CS=9; CL=2; Fingerprint=1959C5
// Hairs-Human:        PENDING
public sealed record LinuxInputNativeLibraryStatus(string Id, string DisplayName, IReadOnlyList<string> LibraryNames,
    bool IsAvailable, string? LoadedLibraryName, string Diagnostic);

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=9; CL=2; Fingerprint=AA46AC
// Hairs-Human:        PENDING
public static class LinuxInputNativeLibraryProbe
{
    public static LinuxInputNativeLibraryRequirement Udev { get; } = new(
        "udev",
        "udev device discovery",
        ["libudev.so.1", "libudev.so"],
        Required: false);

    public static LinuxInputNativeLibraryRequirement Sane { get; } = new(
        "sane",
        "SANE scanner backend",
        ["libsane.so.1", "libsane.so"],
        Required: false);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=CB13A3
    // Hairs-Human:        PENDING
    public static IReadOnlyList<LinuxInputNativeLibraryStatus> CheckBaseline() => [Check(Udev), Check(Sane)];

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=9; CL=2; Fingerprint=8A6AD3
    // Hairs-Human:        PENDING
    public static LinuxInputNativeLibraryStatus Check(LinuxInputNativeLibraryRequirement requirement)
    {
        ArgumentNullException.ThrowIfNull(requirement);

        foreach (string libraryName in requirement.LibraryNames)
        {
            if (string.IsNullOrWhiteSpace(libraryName))
                continue;

            if (!Broiler.Native.NativeLibraryProbe.IsAvailable(libraryName))
                continue;
            return new LinuxInputNativeLibraryStatus(requirement.Id, requirement.DisplayName,
                requirement.LibraryNames, IsAvailable: true, LoadedLibraryName: libraryName,
                Diagnostic: $"{requirement.DisplayName} is available via {libraryName}.");
        }

        string tried = string.Join(", ", requirement.LibraryNames);
        string required = requirement.Required ? "required" : "optional";

        return new LinuxInputNativeLibraryStatus(requirement.Id, requirement.DisplayName,
            requirement.LibraryNames, IsAvailable: false, LoadedLibraryName: null,
            Diagnostic: $"{requirement.DisplayName} is {required} but no candidate native library could be loaded. Tried: {tried}.");
    }
}
