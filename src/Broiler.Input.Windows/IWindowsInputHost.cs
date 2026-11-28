// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           2
// Human-reviewed:   0/3
// IP risk:          None
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Input.Windows;

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=BBFBD9
// Hairs-Human:        PENDING
public interface IWindowsInputHost
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=8E0398
    // Hairs-Human:        PENDING
    event Action<WindowsInputMessage>? MessageReceived;

    IntPtr MessageWindowHandle { get; }

    bool IsOnHostThread { get; }

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=5DEA41
    // Hairs-Human:        PENDING
    bool TryPost(Action callback);
}
