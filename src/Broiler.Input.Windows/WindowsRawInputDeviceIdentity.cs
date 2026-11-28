// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           2
// Human-reviewed:   0/2
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       2
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=714A07
// Hairs-Human:        PENDING
public readonly record struct WindowsRawInputDeviceIdentity
{
    public WindowsRawInputDeviceIdentity(IntPtr deviceHandle) => DeviceHandle = deviceHandle;

    public IntPtr DeviceHandle { get; }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=FEF5C8
    // Hairs-Human:        PENDING
    public InputDeviceId ToInputDeviceId() => InputDeviceId.FromOpaqueValue("windows:raw:" + DeviceHandle.ToInt64().ToString("X"));
}
