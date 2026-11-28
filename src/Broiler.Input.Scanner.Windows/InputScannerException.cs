// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   1
// Annotated:        1/1
// Exempt:           2
// Human-reviewed:   0/1
// IP risk:          None
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       1
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Scanner.Windows;

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=14576A
// Hairs-Human:        PENDING
public sealed class InputScannerException(InputFault fault, ScannerFaultCode faultCode = ScannerFaultCode.None)
    : InvalidOperationException(fault?.Message, fault?.Exception)
{
    public InputFault Fault { get; } = fault ?? throw new ArgumentNullException(nameof(fault));

    public ScannerFaultCode FaultCode { get; } = faultCode;
}
