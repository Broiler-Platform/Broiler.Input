// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   0
// Annotated:        0/0
// Exempt:           11
// Human-reviewed:   0/0
// IP risk:          not assessed
// Security risk:    not assessed
// Criteria:         0/0
// Resource impact:  not assessed
// Unverified:       0
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Input;

public enum InputErrorCategory
{
    Unknown = 0,
    DeviceNotFound,
    DeviceRemoved,
    DeviceBusy,
    PermissionDenied,
    UnsupportedCapability,
    NativeFailure,
    CaptureDiscontinuity,
    HostUnavailable,
    OperationCanceled,
}
