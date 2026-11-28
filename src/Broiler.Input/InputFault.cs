// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           5
// Human-reviewed:   0/2
// IP risk:          None
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       2
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input;

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=6A1402
// Hairs-Human:        PENDING
public sealed class InputFault(InputErrorCategory category, string message, Exception? exception = null,
    int? nativeErrorCode = null, string? nativeFacility = null)
{
    public InputErrorCategory Category { get; } = category;

    public string Message { get; } = string.IsNullOrWhiteSpace(message) ? category.ToString() : message;

    public Exception? Exception { get; } = exception;

    public int? NativeErrorCode { get; } = nativeErrorCode;

    public string? NativeFacility { get; } = nativeFacility;

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=D5F7E7
    // Hairs-Human:        PENDING
    public override string ToString() => Message;
}
