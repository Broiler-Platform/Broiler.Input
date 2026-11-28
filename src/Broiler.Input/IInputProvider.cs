// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           0
// Human-reviewed:   0/3
// IP risk:          None
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Broiler.Input;

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=B84F59
// Hairs-Human:        PENDING
public interface IInputProvider<TDevice, in TOptions> where TDevice : InputDevice
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=E2C64C
    // Hairs-Human:        PENDING
    ValueTask<IReadOnlyList<InputDeviceDescriptor>> GetDevicesAsync(CancellationToken cancellationToken = default);

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=6F025F
    // Hairs-Human:        PENDING
    ValueTask<TDevice> OpenAsync(InputDeviceDescriptor descriptor, TOptions options, 
        CancellationToken cancellationToken = default);
}
