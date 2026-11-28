// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   1
// Annotated:        1/1
// Exempt:           1
// Human-reviewed:   0/1
// IP risk:          None
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       1
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Microphone.Windows;

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=BB1A88
// Hairs-Human:        PENDING
public sealed class InputMicrophoneException(InputFault fault) : InvalidOperationException(fault?.Message)
{
    public InputFault Fault { get; } = fault ?? throw new ArgumentNullException(nameof(fault));
}
