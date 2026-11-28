// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   7
// Annotated:        7/7
// Exempt:           0
// Human-reviewed:   0/7
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       7
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.Native.Linux.Input;
using System;
using System.IO;

namespace Broiler.Input.Linux;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=B963FA
// Hairs-Human:        PENDING
internal static class LinuxEvdevFaults
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=7BBEB5
    // Hairs-Human:        PENDING
    public static LinuxInputException CreateException(int errno, string operation, string eventName, Exception? exception = null) =>
        new(CreateFault(errno, operation, eventName, exception));

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=815DCF
    // Hairs-Human:        PENDING
    public static InputFault CreateFault(int errno, string operation, string eventName, Exception? exception = null)
    {
        InputErrorCategory category = errno switch
        {
            LinuxNativeMethods.EACCES or LinuxNativeMethods.EPERM => InputErrorCategory.PermissionDenied,
            LinuxNativeMethods.ENOENT => InputErrorCategory.DeviceNotFound,
            LinuxNativeMethods.ENODEV or LinuxNativeMethods.EIO => InputErrorCategory.DeviceRemoved,
            LinuxNativeMethods.EBUSY => InputErrorCategory.DeviceBusy,
            _ => InputErrorCategory.NativeFailure,
        };

        return new InputFault(category, $"Linux evdev {operation} failed for {eventName}: {MessageFor(errno)}", 
            exception, errno, "evdev");
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=43DC70
    // Hairs-Human:        PENDING
    public static LinuxInputException CreateException(IOException exception, string operation, string eventName) =>
        new(new InputFault(InputErrorCategory.NativeFailure, $"Linux evdev {operation} failed for {eventName}.", exception, null, "evdev"));

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=4AED41
    // Hairs-Human:        PENDING
    public static InputFault CreateDeviceRemoved(string eventName) =>
        new(InputErrorCategory.DeviceRemoved, $"Linux evdev event device {eventName} was removed or stopped producing readable input.", null, LinuxNativeMethods.ENODEV, "evdev");

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=93A1EC
    // Hairs-Human:        PENDING
    public static InputFault CreateCaptureDiscontinuity(string eventName) =>
        new(InputErrorCategory.CaptureDiscontinuity, $"Linux evdev reported SYN_DROPPED for {eventName}; pending relative input was discarded.", null, null, "evdev");

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=759F3A
    // Hairs-Human:        PENDING
    private static string MessageFor(int errno) =>
        errno switch
        {
            LinuxNativeMethods.EACCES or LinuxNativeMethods.EPERM => "permission denied. Check input group membership, udev rules, container device pass-through, or seat-broker policy.",
            LinuxNativeMethods.ENOENT => "event device was not found.",
            LinuxNativeMethods.ENODEV or LinuxNativeMethods.EIO => "event device was removed.",
            LinuxNativeMethods.EBUSY => "event device is busy.",
            LinuxNativeMethods.EAGAIN => "event device would block.",
            LinuxNativeMethods.EINTR => "system call was interrupted.",
            _ => "native failure errno " + errno + ".",
        };
}
