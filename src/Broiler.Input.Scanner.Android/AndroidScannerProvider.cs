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
// Resource impact:  1/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using Broiler.Input.Android;

namespace Broiler.Input.Scanner.Android;

/// <summary>
/// Opens <see cref="AndroidScannerInputDevice"/> instances for document or image scanners registered by the Android host.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=546900
// Hairs-Human:        PENDING
public sealed class AndroidScannerProvider(AndroidUptimeInputClock? clock = null)
    : AndroidInputProvider<ScannerInputDevice, ScannerOpenOptions>(clock), IScannerInputProvider
{
    /// <summary>
    /// Registers a default Android document scanner and returns its descriptor.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=38764B
    // Hairs-Human:        PENDING
    public InputDeviceDescriptor RegisterDefaultScanner(
        string? displayName = null,
        bool supportsFeeder = false,
        bool supportsDuplex = false)
    {
        InputDeviceDescriptor descriptor = AndroidInputDescriptors.Scanner(
            displayName: displayName,
            supportsFeeder: supportsFeeder,
            supportsDuplex: supportsDuplex);
        RegisterDevice(descriptor);
        return descriptor;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=9341C3
    // Hairs-Human:        PENDING
    protected override ScannerInputDevice CreateDevice(InputDeviceDescriptor descriptor, ScannerOpenOptions options)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        return new AndroidScannerInputDevice(descriptor, Clock, options);
    }
}
