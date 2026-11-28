// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   5
// Annotated:        5/5
// Exempt:           1
// Human-reviewed:   0/5
// IP risk:          Low
// Security risk:    High
// Criteria:         4/4
// Resource impact:  3/10 max
// Unverified:       5
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Broiler.Input.Linux;

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=CA3BA9
// Hairs-Human:        PENDING
public sealed record LinuxEventDeviceAccessStatus(string InputDirectory, bool DirectoryExists, int EventDeviceCount,
    int ReadableEventDeviceCount, string Diagnostic);

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=A2BF02
// Hairs-Falsified-If: Probing fails to close an opened event device FileStream or misreports unreadable/missing device nodes as available.
// Hairs-Human:        PENDING
public static class LinuxEventDeviceAccessProbe
{
    public const string DefaultInputDirectory = "/dev/input";

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=9D932A
    // Hairs-Falsified-If: Directory.EnumerateFiles matches non-device files or throws an unhandled PathTooLongException/SecurityException for malformed inputDirectory values.
    // Hairs-Human:        PENDING
    public static IReadOnlyList<string> GetEventDevicePaths(string inputDirectory = DefaultInputDirectory)
    {
        if (string.IsNullOrWhiteSpace(inputDirectory) || !Directory.Exists(inputDirectory))
            return [];

        try
        {
            return [.. Directory.EnumerateFiles(inputDirectory, "event*").OrderBy(static path => path, StringComparer.Ordinal)];
        }
        catch (UnauthorizedAccessException)
        {
            return [];
        }
        catch (IOException)
        {
            return [];
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=0F219C
    // Hairs-Falsified-If: CheckEventDeviceAccess reports ReadableEventDeviceCount > 0 when devices cannot be read or leaks open handles across device iterations.
    // Hairs-Human:        PENDING
    public static LinuxEventDeviceAccessStatus CheckEventDeviceAccess(string inputDirectory = DefaultInputDirectory)
    {
        if (string.IsNullOrWhiteSpace(inputDirectory))
        {
            return new LinuxEventDeviceAccessStatus(inputDirectory, DirectoryExists: false, EventDeviceCount: 0, ReadableEventDeviceCount: 0,
                Diagnostic: "No input directory was supplied.");
        }

        if (!Directory.Exists(inputDirectory))
        {
            return new LinuxEventDeviceAccessStatus(inputDirectory, DirectoryExists: false, EventDeviceCount: 0, ReadableEventDeviceCount: 0,
                Diagnostic: $"{inputDirectory} does not exist. Linux evdev input requires /dev/input/event* devices.");
        }

        IReadOnlyList<string> eventDevices = GetEventDevicePaths(inputDirectory);
        int readable = 0;

        foreach (string eventDevice in eventDevices)
        {
            if (CanOpenForRead(eventDevice))
                readable++;
        }

        string diagnostic = eventDevices.Count switch
        {
            0 => $"{inputDirectory} exists but no event* devices were found.",
            _ when readable == 0 => $"{eventDevices.Count} event device(s) were found, but none could be opened for reading. Check input group, udev rules, container device pass-through, or seat-broker policy.",
            _ => $"{readable} of {eventDevices.Count} event device(s) can be opened for reading.",
        };

        return new LinuxEventDeviceAccessStatus(inputDirectory, DirectoryExists: true, eventDevices.Count, readable, diagnostic);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=3F11D3
    // Hairs-Falsified-If: File.Open fails to dispose the FileStream on unexpected exceptions or blocks when opening a non-seekable device node.
    // Hairs-Human:        PENDING
    private static bool CanOpenForRead(string path)
    {
        try
        {
            using FileStream stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            return stream.CanRead;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
        catch (IOException)
        {
            return false;
        }
    }
}
