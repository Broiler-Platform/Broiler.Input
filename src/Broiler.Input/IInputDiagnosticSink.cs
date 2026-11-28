// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           2
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Input;

// Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=F9FA17
// Hairs-Human:        PENDING
public interface IInputDiagnosticSink
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=9FFB3D
    // Hairs-Human:        PENDING
    void Write(InputDiagnosticEvent inputEvent);
}

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=6E41A8
// Hairs-Human:        PENDING
public sealed class NullInputDiagnosticSink : IInputDiagnosticSink
{
    public static NullInputDiagnosticSink Shared { get; } = new();

    private NullInputDiagnosticSink()
    {
    }

    // Hairs-AI:           Origin=AI; IP=None; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=DD3A9E
    // Hairs-Human:        PENDING
    public void Write(InputDiagnosticEvent inputEvent)
    {
    }
}
