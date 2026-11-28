// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           2
// Human-reviewed:   0/2
// IP risk:          None
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       2
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Scanner.Linux;

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=4AF0B4
// Hairs-Human:        PENDING
public sealed class InputScannerException : InvalidOperationException
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=1B7157
    // Hairs-Human:        PENDING
    public InputScannerException(InputFault fault, ScannerFaultCode faultCode = ScannerFaultCode.None)
        : base(fault?.Message ?? throw new ArgumentNullException(nameof(fault)), fault.Exception)
    {
        Fault = fault;
        FaultCode = faultCode;
    }

    public InputFault Fault { get; }

    public ScannerFaultCode FaultCode { get; }
}
