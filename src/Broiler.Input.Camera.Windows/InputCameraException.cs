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

namespace Broiler.Input.Camera.Windows;

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=CB2BA2
// Hairs-Human:        PENDING
public sealed class InputCameraException(InputFault fault) : InvalidOperationException(fault?.Message, fault?.Exception)
{
    public InputFault Fault { get; } = fault ?? throw new ArgumentNullException(nameof(fault));
}
