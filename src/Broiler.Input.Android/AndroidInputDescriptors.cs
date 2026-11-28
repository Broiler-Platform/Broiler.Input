// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   7
// Annotated:        7/7
// Exempt:           1
// Human-reviewed:   0/7
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       7
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Collections.Generic;
using System.Globalization;

namespace Broiler.Input.Android;

/// <summary>
/// Builds <see cref="InputDeviceDescriptor"/> values for Android input devices.
/// </summary>
/// <remarks>
/// Android identifies devices with an <c>InputDevice</c> id that is only unique within a boot, so
/// the opaque Broiler id is prefixed per kind. A host that enumerates
/// <c>InputDevice.getDeviceIds()</c> passes the real ids; a host that has only the built-in
/// touchscreen can use the <c>Default*</c> descriptors.
/// </remarks>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A465F2
// Hairs-Human:        PENDING
public static class AndroidInputDescriptors
{
    /// <summary>The device id Android uses for events that are not attributable to a real device.</summary>
    public const int VirtualDeviceId = -1;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6F93F4
    // Hairs-Human:        PENDING
    public static InputDeviceDescriptor Touch(int androidDeviceId = VirtualDeviceId, string? displayName = null,
        bool supportsPressure = false, int maximumContacts = 0) =>
        new(InputDeviceId.FromOpaqueValue("android:touch:" + androidDeviceId.ToString(CultureInfo.InvariantCulture)),
            InputKind.Touch, displayName ?? "Android touch screen", InputDeviceAvailability.Available,
            BuildCapabilities(
                ("android.device-id", androidDeviceId.ToString(CultureInfo.InvariantCulture)),
                ("touch.pressure", supportsPressure ? "true" : "false"),
                ("touch.maximum-contacts", maximumContacts > 0 ? maximumContacts.ToString(CultureInfo.InvariantCulture) : "unknown")));

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=791144
    // Hairs-Human:        PENDING
    public static InputDeviceDescriptor Pen(int androidDeviceId = VirtualDeviceId, string? displayName = null,
        bool supportsPressure = true, bool supportsTilt = false,
        bool supportsEraser = false) =>
        new(InputDeviceId.FromOpaqueValue("android:pen:" + androidDeviceId.ToString(CultureInfo.InvariantCulture)),
            InputKind.Pen, displayName ?? "Android stylus", InputDeviceAvailability.Available,
            BuildCapabilities(
                ("android.device-id", androidDeviceId.ToString(CultureInfo.InvariantCulture)),
                ("pen.pressure", supportsPressure ? "true" : "false"),
                ("pen.tilt", supportsTilt ? "true" : "false"),
                ("pen.eraser", supportsEraser ? "true" : "false")));

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=16CE6C
    // Hairs-Human:        PENDING
    public static InputDeviceDescriptor Keyboard(int androidDeviceId = VirtualDeviceId,
        string? displayName = null, bool isPhysical = false) =>
        new(InputDeviceId.FromOpaqueValue("android:keyboard:" + androidDeviceId.ToString(CultureInfo.InvariantCulture)),
            InputKind.Keyboard, displayName ?? (isPhysical ? "Android hardware keyboard" : "Android keyboard"),
            InputDeviceAvailability.Available,
            BuildCapabilities(
                ("android.device-id", androidDeviceId.ToString(CultureInfo.InvariantCulture)),
                ("keyboard.physical", isPhysical ? "true" : "false")));

    /// <summary>
    /// The IME text device. It uses a keyboard descriptor because
    /// <c>Broiler.Input.Text.TextInputDevice</c> requires one.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=6E322D
    // Hairs-Human:        PENDING
    public static InputDeviceDescriptor Text(string? displayName = null) =>
        new(InputDeviceId.FromOpaqueValue("android:text:ime"), InputKind.Keyboard,
            displayName ?? "Android input method", InputDeviceAvailability.Available,
            BuildCapabilities(
                ("text.composition", "true"),
                ("text.source", "android.view.inputmethod.InputConnection")));

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=D6D8EC
    // Hairs-Human:        PENDING
    public static InputDeviceDescriptor Scanner(int androidDeviceId = VirtualDeviceId,
        string? displayName = null, bool supportsFeeder = false, bool supportsDuplex = false) =>
        new(InputDeviceId.FromOpaqueValue("android:scanner:" + androidDeviceId.ToString(CultureInfo.InvariantCulture)),
            InputKind.Scanner, displayName ?? "Android document scanner", InputDeviceAvailability.Available,
            BuildCapabilities(
                ("android.device-id", androidDeviceId.ToString(CultureInfo.InvariantCulture)),
                ("scanner.capture.source", "android-host"),
                ("scanner.feeder", supportsFeeder ? "true" : "false"),
                ("scanner.duplex", supportsDuplex ? "true" : "false")));

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=FDE1F3
    // Hairs-Human:        PENDING
    private static IEnumerable<InputCapability> BuildCapabilities(params (string Name, string Value)[] capabilities)
    {
        foreach ((string name, string value) in capabilities)
            yield return new InputCapability(name, value);
    }
}
