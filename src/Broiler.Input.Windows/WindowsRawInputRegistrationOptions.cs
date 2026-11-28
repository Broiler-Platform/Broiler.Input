// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           0
// Human-reviewed:   0/2
// IP risk:          Low
// Security risk:    Medium
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       2
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=FA4491
// Hairs-Human:        PENDING
public sealed record WindowsRawInputRegistrationOptions(bool ReceiveInputWhenNotFocused = false, bool SuppressLegacyMessages = false,
    bool ObserveDeviceChanges = true, bool AcknowledgeBackgroundInput = false)
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=631E36
    // Hairs-Human:        PENDING
    public void Validate(IntPtr targetWindow)
    {
        if (!ReceiveInputWhenNotFocused)
            return;

        if (targetWindow == IntPtr.Zero)
            throw new ArgumentException("Background Raw Input registration requires a target window.", nameof(targetWindow));

        if (!AcknowledgeBackgroundInput)
            throw new InvalidOperationException("Background Raw Input requires explicit acknowledgement.");
    }
}
