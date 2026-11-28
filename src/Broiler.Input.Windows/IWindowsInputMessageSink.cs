// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           0
// Human-reviewed:   0/2
// IP risk:          None
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       2
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Input.Windows;

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=97E61B
// Hairs-Human:        PENDING
public interface IWindowsInputMessageSink
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; Fingerprint=F03EE9
    // Hairs-Human:        PENDING
    bool ProcessMessage(in WindowsInputMessage message);
}
