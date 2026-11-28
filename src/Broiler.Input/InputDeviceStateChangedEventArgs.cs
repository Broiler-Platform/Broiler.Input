// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   1
// Annotated:        1/1
// Exempt:           3
// Human-reviewed:   0/1
// IP risk:          None
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       1
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input;

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=E84438
// Hairs-Human:        PENDING
public sealed class InputDeviceStateChangedEventArgs(InputDeviceState previousState,
    InputDeviceState currentState, InputTimestamp timestamp) : EventArgs
{
    public InputDeviceState PreviousState { get; } = previousState;

    public InputDeviceState CurrentState { get; } = currentState;

    public InputTimestamp Timestamp { get; } = timestamp;
}
