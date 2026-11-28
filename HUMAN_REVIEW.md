# Human Review: Broiler.Input

GENERATED - DO NOT EDIT MANUALLY. Regenerate with
`dotnet tool run hairs -- assurance generate --root .`, which rewrites this file,
`CODE-ASSURANCE.md`, `hairs.manifest.json` and every generated source header from the
product tree.

> **Status: PENDING.** Human-reviewed: 0 of 972 relevant units. `dotnet tool run hairs -- assurance check --root . --release`
> fails while any relevant unit is without a decision bound to its current fingerprint.

## 1. How To Use This File

Read it; do not edit it. A decision about a code unit is the `// Hairs-Human:` line on that
unit's declaration, and every table below is read out of those lines. There is nothing here
to fill in and nothing here to leave blank.

## 2. How A Review Is Recorded

In one place: the `// Hairs-Human:` line of the assurance annotation that sits on the
declaration being read. Nothing in this file is edited by hand, no second document carries a
per-item checklist, and no list of permitted aliases exists to be added to.

```csharp
// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=4A3BFD
// Hairs-Falsified-If: a negative value reaches the running total
// Hairs-Human:        PENDING
```

The last line has four shapes. A human writes three of them; the generator writes the fourth
and may never invent an alias, which the check asserts in both directions.

| Line | Meaning |
|---|---|
| `PENDING` | Nobody has recorded a decision for this unit. The generator leaves it exactly as it stands. |
| `<alias>` | A human states their own alias and leaves the machine field to the generator, which fills it with the declaration's fingerprint at the next run. |
| `<alias>; Fingerprint=<six hex>` | A decision bound to one exact version of one declaration. |
| `STALE; Previous=<alias>@<fingerprint>` | Written by the generator when the code moved after a decision. Only a human clears it, by stating their alias again. |

A human may state their own `IP=`, `Security=`, `Resources=`, `CS=` and `CL=` assessment beside their alias,
which is how a reader disagrees with the machine assessment on the line above: an assessment is
a comment and moves no fingerprint, so there is nowhere else to say it.

**No branch, commit or tag is recorded in this file.** Each decision names the fingerprint of
the declaration it was made against, and the state machine compares that value with the
declaration as it now stands. A commit says a tree moved; a fingerprint says whether this unit
did, which is the narrower and the more useful of the two.

## 3. Summary

| Metric | Value |
|---|---:|
| Files scanned | 235 |
| Code units | 2176 |
| Relevant | 972 |
| Exempt | 1204 |
| Assessed | 972 of 972 (100%) |
| Human reviewed | 0 of 972 (0%) |
| Unverified | 972 |
| Aliases naming a decision | 0 |

## 4. Review States

One row per state of the machine that reads the two lines. The states are computed from the
annotations and the current fingerprints; nothing stores them.

| State | Units |
|---|---:|
| NEW | 0 |
| AI_ASSESSED | 0 |
| HUMAN_PENDING | 972 |
| HUMAN_APPROVED_PENDING_FINGERPRINT | 0 |
| VERIFIED | 0 |
| STALE | 0 |
| EXEMPT | 1204 |

## 5. Aliases In The Tree

No alias appears on a human line anywhere in the product tree. Nobody has recorded a
decision about any unit of this component.

## 6. Coverage By File

One row per covered file, carrying that file's generated header. `Unverified` counts the
relevant units in a state that blocks a release.

| File | Units | Relevant | Exempt | Unverified | IP risk | Security risk | Criteria |
|---|---:|---:|---:|---:|---|---|---:|
| `src/Broiler.Input.Android/AndroidCoordinateSpace.cs` | 6 | 4 | 2 | 4 | Low | Medium | 0/0 |
| `src/Broiler.Input.Android/AndroidInputDescriptors.cs` | 8 | 7 | 1 | 7 | Low | Low | 0/0 |
| `src/Broiler.Input.Android/AndroidInputFaults.cs` | 7 | 7 | 0 | 7 | Low | Low | 0/0 |
| `src/Broiler.Input.Android/AndroidInputProvider.cs` | 13 | 9 | 4 | 9 | Low | High | 7/7 |
| `src/Broiler.Input.Android/AndroidInputSource.cs` | 22 | 4 | 18 | 4 | Low | Low | 0/0 |
| `src/Broiler.Input.Android/AndroidKeyEventConstants.cs` | 91 | 1 | 90 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Android/AndroidKeyboardKeyMap.cs` | 8 | 8 | 0 | 8 | Low | Low | 0/0 |
| `src/Broiler.Input.Android/AndroidModifierTranslation.cs` | 3 | 3 | 0 | 3 | Low | Low | 0/0 |
| `src/Broiler.Input.Android/AndroidMotionEventConstants.cs` | 31 | 3 | 28 | 3 | Low | Low | 0/0 |
| `src/Broiler.Input.Android/AndroidMotionSample.cs` | 14 | 5 | 9 | 5 | Low | Low | 0/0 |
| `src/Broiler.Input.Android/AndroidPointerRouting.cs` | 9 | 4 | 5 | 4 | Low | Low | 0/0 |
| `src/Broiler.Input.Android/AndroidPointerSample.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Android/AndroidUptimeInputClock.cs` | 9 | 6 | 3 | 6 | Low | High | 3/3 |
| `src/Broiler.Input.Android/IAndroidInputDevice.cs` | 3 | 3 | 0 | 3 | None | Low | 0/0 |
| `src/Broiler.Input.Camera.Windows/InputCameraException.cs` | 2 | 1 | 1 | 1 | None | Low | 0/0 |
| `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` | 37 | 20 | 17 | 20 | Low | Critical | 12/12 |
| `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` | 19 | 14 | 5 | 14 | Low | Critical | 9/9 |
| `src/Broiler.Input.Camera.Windows/WindowsCameraInputDevice.cs` | 10 | 9 | 1 | 9 | Low | High | 4/4 |
| `src/Broiler.Input.Camera.Windows/WindowsCameraMediaType.cs` | 7 | 7 | 0 | 7 | Low | High | 3/3 |
| `src/Broiler.Input.Camera.Windows/WindowsCameraProvider.cs` | 10 | 7 | 3 | 7 | Low | High | 4/4 |
| `src/Broiler.Input.Camera.Windows/WindowsMediaFoundationLifetime.cs` | 12 | 9 | 3 | 9 | Low | High | 3/3 |
| `src/Broiler.Input.Camera/CameraCapability.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Camera/CameraCaptureState.cs` | 7 | 0 | 7 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Camera/CameraCaptureStateChangedEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Camera/CameraCaptureStatistics.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Camera/CameraColorSpace.cs` | 5 | 0 | 5 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Camera/CameraFormat.cs` | 8 | 3 | 5 | 3 | Low | Medium | 0/0 |
| `src/Broiler.Input.Camera/CameraFrameDeliveryMode.cs` | 3 | 0 | 3 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Camera/CameraFrameFlags.cs` | 6 | 0 | 6 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Camera/CameraFrameLease.cs` | 13 | 4 | 9 | 4 | Low | High | 3/3 |
| `src/Broiler.Input.Camera/CameraFramePlane.cs` | 7 | 2 | 5 | 2 | Low | Medium | 0/0 |
| `src/Broiler.Input.Camera/CameraFrameReadyEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Camera/CameraInputDevice.cs` | 16 | 11 | 5 | 11 | Low | High | 3/3 |
| `src/Broiler.Input.Camera/CameraLatestFramePreviewAdapter.cs` | 9 | 5 | 4 | 5 | Low | High | 4/4 |
| `src/Broiler.Input.Camera/CameraOpenOptions.cs` | 6 | 3 | 3 | 3 | Low | Low | 0/0 |
| `src/Broiler.Input.Camera/CameraPixelFormat.cs` | 9 | 0 | 9 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Camera/CameraRotation.cs` | 5 | 0 | 5 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Camera/CameraSessionOptions.cs` | 8 | 2 | 6 | 2 | Low | Low | 0/0 |
| `src/Broiler.Input.Camera/ICameraInputProvider.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Keyboard.Android/AndroidKeyEventSample.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Keyboard.Android/AndroidKeyboardInputDevice.cs` | 16 | 11 | 5 | 11 | Low | Medium | 0/0 |
| `src/Broiler.Input.Keyboard.Android/AndroidKeyboardProvider.cs` | 3 | 3 | 0 | 3 | Low | Medium | 0/0 |
| `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardEventTranslator.cs` | 11 | 10 | 1 | 10 | Low | Medium | 0/0 |
| `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardInputDevice.cs` | 16 | 10 | 6 | 10 | Low | High | 6/6 |
| `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardProvider.cs` | 10 | 7 | 3 | 7 | Low | High | 4/4 |
| `src/Broiler.Input.Keyboard.Windows/NativeImports.cs` | 0 | 0 | 0 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Keyboard.Windows/WindowsKeyboardInputDevice.cs` | 49 | 14 | 35 | 14 | Low | High | 2/2 |
| `src/Broiler.Input.Keyboard.Windows/WindowsKeyboardProvider.cs` | 13 | 10 | 3 | 10 | Low | High | 4/4 |
| `src/Broiler.Input.Keyboard/IKeyboardInputProvider.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Keyboard/KeyboardCompositionEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Keyboard/KeyboardCompositionState.cs` | 6 | 0 | 6 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Keyboard/KeyboardDeadKeyEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Keyboard/KeyboardInputDevice.cs` | 12 | 12 | 0 | 12 | Low | Medium | 0/0 |
| `src/Broiler.Input.Keyboard/KeyboardKey.cs` | 6 | 4 | 2 | 4 | Low | Medium | 0/0 |
| `src/Broiler.Input.Keyboard/KeyboardKeyEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Keyboard/KeyboardKeyLocation.cs` | 5 | 0 | 5 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Keyboard/KeyboardKeyTransition.cs` | 3 | 0 | 3 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Keyboard/KeyboardLayoutChangedEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Keyboard/KeyboardModifierState.cs` | 13 | 0 | 13 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Keyboard/KeyboardOpenOptions.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Keyboard/KeyboardTextEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Legacy/LegacyKeyEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Legacy/LegacyMouseWheelEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Legacy/LegacyPointerEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Legacy/LegacyTextInputEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Legacy/LegacyWindowInputAdapter.cs` | 29 | 19 | 10 | 19 | Low | Medium | 0/0 |
| `src/Broiler.Input.Linux/AssemblyInfo.cs` | 0 | 0 | 0 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Linux/LinuxEvdevCapabilitySet.cs` | 19 | 14 | 5 | 14 | Low | Low | 0/0 |
| `src/Broiler.Input.Linux/LinuxEvdevConstants.cs` | 119 | 1 | 118 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Linux/LinuxEvdevDeviceCache.cs` | 6 | 4 | 2 | 4 | Low | High | 4/4 |
| `src/Broiler.Input.Linux/LinuxEvdevDeviceDiscovery.cs` | 10 | 10 | 0 | 10 | Low | High | 3/3 |
| `src/Broiler.Input.Linux/LinuxEvdevDeviceInfo.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Linux/LinuxEvdevDeviceKind.cs` | 3 | 0 | 3 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Linux/LinuxEvdevFaults.cs` | 7 | 7 | 0 | 7 | Low | Low | 0/0 |
| `src/Broiler.Input.Linux/LinuxEvdevProviderOptions.cs` | 3 | 3 | 0 | 3 | Low | Medium | 0/0 |
| `src/Broiler.Input.Linux/LinuxEventDeviceAccessProbe.cs` | 6 | 5 | 1 | 5 | Low | High | 4/4 |
| `src/Broiler.Input.Linux/LinuxEventDeviceReadLoop.cs` | 7 | 5 | 2 | 5 | Low | High | 5/5 |
| `src/Broiler.Input.Linux/LinuxEventDeviceStream.cs` | 10 | 5 | 5 | 5 | Low | High | 5/5 |
| `src/Broiler.Input.Linux/LinuxInputDependencyReport.cs` | 3 | 3 | 0 | 3 | Low | Low | 0/0 |
| `src/Broiler.Input.Linux/LinuxInputEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Linux/LinuxInputEventParser.cs` | 9 | 6 | 3 | 6 | Low | High | 3/3 |
| `src/Broiler.Input.Linux/LinuxInputException.cs` | 2 | 1 | 1 | 1 | None | Low | 0/0 |
| `src/Broiler.Input.Linux/LinuxNativeLibraryProbe.cs` | 7 | 5 | 2 | 5 | Low | Medium | 0/0 |
| `src/Broiler.Input.Linux/LinuxReadLoopSession.cs` | 7 | 3 | 4 | 3 | Low | High | 3/3 |
| `src/Broiler.Input.Microphone.Windows/InputMicrophoneException.cs` | 2 | 1 | 1 | 1 | None | Low | 0/0 |
| `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` | 35 | 18 | 17 | 18 | Low | Critical | 10/10 |
| `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` | 18 | 14 | 4 | 14 | Low | Critical | 8/8 |
| `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneInputDevice.cs` | 10 | 9 | 1 | 9 | Low | High | 3/3 |
| `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneProvider.cs` | 11 | 7 | 4 | 7 | Low | High | 4/4 |
| `src/Broiler.Input.Microphone.Windows/WindowsWasapiLifetime.cs` | 6 | 6 | 0 | 6 | Low | Low | 0/0 |
| `src/Broiler.Input.Microphone/IMicrophoneInputProvider.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Microphone/MicrophoneBufferFlags.cs` | 5 | 0 | 5 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Microphone/MicrophoneBufferLease.cs` | 12 | 5 | 7 | 5 | Low | High | 3/3 |
| `src/Broiler.Input.Microphone/MicrophoneBufferReadyEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Microphone/MicrophoneCaptureState.cs` | 7 | 0 | 7 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Microphone/MicrophoneCaptureStateChangedEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Microphone/MicrophoneCaptureStatistics.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Microphone/MicrophoneEndpointRole.cs` | 4 | 0 | 4 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Microphone/MicrophoneFormat.cs` | 8 | 4 | 4 | 4 | Low | Medium | 0/0 |
| `src/Broiler.Input.Microphone/MicrophoneInputDevice.cs` | 14 | 10 | 4 | 10 | Low | High | 3/3 |
| `src/Broiler.Input.Microphone/MicrophoneOpenOptions.cs` | 7 | 3 | 4 | 3 | Low | Medium | 0/0 |
| `src/Broiler.Input.Microphone/MicrophoneSampleFormat.cs` | 6 | 0 | 6 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Microphone/MicrophoneSessionOptions.cs` | 7 | 2 | 5 | 2 | Low | Medium | 0/0 |
| `src/Broiler.Input.Mouse.Linux/LinuxMouseEventTranslator.cs` | 52 | 20 | 32 | 20 | Low | Medium | 0/0 |
| `src/Broiler.Input.Mouse.Linux/LinuxMouseInputDevice.cs` | 20 | 12 | 8 | 12 | Low | High | 6/6 |
| `src/Broiler.Input.Mouse.Linux/LinuxMouseProvider.cs` | 10 | 7 | 3 | 7 | Low | High | 4/4 |
| `src/Broiler.Input.Mouse.Windows/NativeImports.cs` | 0 | 0 | 0 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Mouse.Windows/WindowsMouseInputDevice.cs` | 27 | 15 | 12 | 15 | Low | High | 1/1 |
| `src/Broiler.Input.Mouse.Windows/WindowsMouseMessageOptions.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Mouse.Windows/WindowsMouseProvider.cs` | 15 | 11 | 4 | 11 | Low | High | 5/5 |
| `src/Broiler.Input.Mouse.Windows/WindowsRawMouseBuffer.cs` | 13 | 7 | 6 | 7 | Low | Medium | 0/0 |
| `src/Broiler.Input.Mouse.Windows/WindowsRawMouseBufferMetrics.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Mouse.Windows/WindowsRawMouseBufferedEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Mouse/IMouseInputProvider.cs` | 1 | 1 | 0 | 1 | None | Low | 0/0 |
| `src/Broiler.Input.Mouse/MouseButton.cs` | 7 | 0 | 7 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Mouse/MouseButtonEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Mouse/MouseButtonTransition.cs` | 3 | 0 | 3 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Mouse/MouseButtons.cs` | 7 | 0 | 7 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Mouse/MouseCaptureLostEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Mouse/MouseInputDevice.cs` | 12 | 12 | 0 | 12 | Low | Medium | 0/0 |
| `src/Broiler.Input.Mouse/MouseLeaveEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Mouse/MouseMoveEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Mouse/MouseOpenOptions.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Mouse/MouseWheelAxis.cs` | 3 | 0 | 3 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Mouse/MouseWheelEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Pen.Android/AndroidPenInputDevice.cs` | 16 | 10 | 6 | 10 | Low | Medium | 0/0 |
| `src/Broiler.Input.Pen.Android/AndroidPenProvider.cs` | 5 | 3 | 2 | 3 | Low | Medium | 0/0 |
| `src/Broiler.Input.Pen.Android/AndroidPenTilt.cs` | 3 | 3 | 0 | 3 | Low | Medium | 0/0 |
| `src/Broiler.Input.Pen/IPenInputProvider.cs` | 1 | 1 | 0 | 1 | None | Low | 0/0 |
| `src/Broiler.Input.Pen/PenButtons.cs` | 4 | 0 | 4 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Pen/PenContactEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Pen/PenContactState.cs` | 6 | 0 | 6 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Pen/PenInputDevice.cs` | 4 | 4 | 0 | 4 | Low | Medium | 0/0 |
| `src/Broiler.Input.Pen/PenOpenOptions.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` | 23 | 12 | 11 | 12 | Low | High | 10/10 |
| `src/Broiler.Input.Scanner.Android/AndroidScannerProvider.cs` | 3 | 3 | 0 | 3 | Low | Low | 0/0 |
| `src/Broiler.Input.Scanner.Linux/AssemblyInfo.cs` | 0 | 0 | 0 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Scanner.Linux/InputScannerException.cs` | 4 | 2 | 2 | 2 | None | Low | 0/0 |
| `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` | 67 | 32 | 35 | 32 | Low | Critical | 13/13 |
| `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` | 35 | 19 | 16 | 19 | Low | High | 12/12 |
| `src/Broiler.Input.Scanner.Linux/LinuxScannerProvider.cs` | 22 | 14 | 8 | 14 | Low | High | 4/4 |
| `src/Broiler.Input.Scanner.Windows/AssemblyInfo.cs` | 0 | 0 | 0 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Scanner.Windows/InputScannerException.cs` | 3 | 1 | 2 | 1 | None | Low | 0/0 |
| `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` | 44 | 22 | 22 | 22 | Low | Critical | 14/14 |
| `src/Broiler.Input.Scanner.Windows/WindowsScannerDeviceEnumerator.cs` | 12 | 9 | 3 | 9 | Low | Critical | 6/6 |
| `src/Broiler.Input.Scanner.Windows/WindowsScannerImageParser.cs` | 7 | 4 | 3 | 4 | Low | High | 2/2 |
| `src/Broiler.Input.Scanner.Windows/WindowsScannerInputDevice.cs` | 10 | 9 | 1 | 9 | Low | High | 3/3 |
| `src/Broiler.Input.Scanner.Windows/WindowsScannerProvider.cs` | 10 | 7 | 3 | 7 | Low | High | 4/4 |
| `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` | 134 | 47 | 87 | 47 | Low | Critical | 39/39 |
| `src/Broiler.Input.Scanner/IScannerInputProvider.cs` | 1 | 1 | 0 | 1 | None | Low | 0/0 |
| `src/Broiler.Input.Scanner/ScannerCapability.cs` | 11 | 2 | 9 | 2 | Low | Medium | 0/0 |
| `src/Broiler.Input.Scanner/ScannerCaptureState.cs` | 9 | 0 | 9 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Scanner/ScannerCaptureStateChangedEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Scanner/ScannerCaptureStatistics.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Scanner/ScannerColorSpace.cs` | 4 | 0 | 4 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Scanner/ScannerDeliveryMode.cs` | 3 | 0 | 3 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Scanner/ScannerFaultCode.cs` | 8 | 0 | 8 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Scanner/ScannerFormat.cs` | 7 | 2 | 5 | 2 | Low | Medium | 0/0 |
| `src/Broiler.Input.Scanner/ScannerImagePlane.cs` | 7 | 2 | 5 | 2 | Low | Medium | 0/0 |
| `src/Broiler.Input.Scanner/ScannerInputDevice.cs` | 20 | 14 | 6 | 14 | Low | High | 3/3 |
| `src/Broiler.Input.Scanner/ScannerOpenOptions.cs` | 6 | 3 | 3 | 3 | Low | Low | 0/0 |
| `src/Broiler.Input.Scanner/ScannerPageFlags.cs` | 7 | 0 | 7 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Scanner/ScannerPageLease.cs` | 16 | 5 | 11 | 5 | Low | High | 3/3 |
| `src/Broiler.Input.Scanner/ScannerPageReadyEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Scanner/ScannerPixelFormat.cs` | 8 | 0 | 8 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Scanner/ScannerPreviewAdapter.cs` | 9 | 5 | 4 | 5 | Low | High | 4/4 |
| `src/Broiler.Input.Scanner/ScannerProgressEvent.cs` | 6 | 2 | 4 | 2 | Low | Medium | 0/0 |
| `src/Broiler.Input.Scanner/ScannerRegion.cs` | 12 | 5 | 7 | 5 | Low | Medium | 0/0 |
| `src/Broiler.Input.Scanner/ScannerRotation.cs` | 5 | 0 | 5 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Scanner/ScannerSessionOptions.cs` | 10 | 2 | 8 | 2 | Low | Medium | 0/0 |
| `src/Broiler.Input.Scanner/ScannerSourceKind.cs` | 6 | 0 | 6 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Text.Android/AndroidEditorSelection.cs` | 3 | 3 | 0 | 3 | Low | Low | 0/0 |
| `src/Broiler.Input.Text.Android/AndroidTextEditRequest.cs` | 10 | 5 | 5 | 5 | Low | Low | 0/0 |
| `src/Broiler.Input.Text.Android/AndroidTextInputDevice.cs` | 28 | 21 | 7 | 21 | Low | Medium | 0/0 |
| `src/Broiler.Input.Text.Android/AndroidTextInputProvider.cs` | 4 | 4 | 0 | 4 | Low | Medium | 0/0 |
| `src/Broiler.Input.Text.Android/IAndroidEditorTextSource.cs` | 5 | 5 | 0 | 5 | None | Low | 0/0 |
| `src/Broiler.Input.Text/ITextInputProvider.cs` | 1 | 1 | 0 | 1 | None | Low | 0/0 |
| `src/Broiler.Input.Text/TextCompositionEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Text/TextCompositionState.cs` | 5 | 0 | 5 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Text/TextInputDevice.cs` | 6 | 6 | 0 | 6 | Low | Medium | 0/0 |
| `src/Broiler.Input.Text/TextInputEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Text/TextInputOpenOptions.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Touch.Android/AndroidTouchInputDevice.cs` | 19 | 13 | 6 | 13 | Low | Medium | 0/0 |
| `src/Broiler.Input.Touch.Android/AndroidTouchProvider.cs` | 5 | 3 | 2 | 3 | Low | Medium | 0/0 |
| `src/Broiler.Input.Touch/ITouchInputProvider.cs` | 1 | 1 | 0 | 1 | None | Low | 0/0 |
| `src/Broiler.Input.Touch/TouchContactEvent.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Touch/TouchContactState.cs` | 5 | 0 | 5 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Touch/TouchInputDevice.cs` | 4 | 4 | 0 | 4 | Low | Medium | 0/0 |
| `src/Broiler.Input.Touch/TouchOpenOptions.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Windows/AssemblyInfo.cs` | 0 | 0 | 0 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Windows/IWindowsInputHost.cs` | 5 | 3 | 2 | 3 | None | Low | 0/0 |
| `src/Broiler.Input.Windows/IWindowsInputMessageSink.cs` | 2 | 2 | 0 | 2 | None | Low | 0/0 |
| `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` | 32 | 17 | 15 | 17 | Low | High | 12/12 |
| `src/Broiler.Input.Windows/WindowsComApartmentScope.cs` | 6 | 4 | 2 | 4 | Low | High | 4/4 |
| `src/Broiler.Input.Windows/WindowsComInterop.cs` | 3 | 3 | 0 | 3 | Low | Critical | 3/3 |
| `src/Broiler.Input.Windows/WindowsInputClock.cs` | 7 | 3 | 4 | 3 | Low | High | 3/3 |
| `src/Broiler.Input.Windows/WindowsInputMessage.cs` | 2 | 2 | 0 | 2 | None | Low | 0/0 |
| `src/Broiler.Input.Windows/WindowsInputMessageDispatcher.cs` | 11 | 7 | 4 | 7 | Low | High | 5/5 |
| `src/Broiler.Input.Windows/WindowsInputMessageSubscription.cs` | 5 | 3 | 2 | 3 | Low | High | 2/2 |
| `src/Broiler.Input.Windows/WindowsMessageIds.cs` | 27 | 1 | 26 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Windows/WindowsRawInputDeviceIdentity.cs` | 4 | 2 | 2 | 2 | Low | Low | 0/0 |
| `src/Broiler.Input.Windows/WindowsRawInputDeviceKind.cs` | 3 | 0 | 3 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input.Windows/WindowsRawInputReader.cs` | 3 | 2 | 1 | 2 | Low | Critical | 2/2 |
| `src/Broiler.Input.Windows/WindowsRawInputRegistrationCoordinator.cs` | 10 | 8 | 2 | 8 | Low | Critical | 5/5 |
| `src/Broiler.Input.Windows/WindowsRawInputRegistrationLease.cs` | 11 | 4 | 7 | 4 | Low | High | 3/3 |
| `src/Broiler.Input.Windows/WindowsRawInputRegistrationOptions.cs` | 2 | 2 | 0 | 2 | Low | Medium | 0/0 |
| `src/Broiler.Input.Windows/WindowsRawInputReport.cs` | 6 | 3 | 3 | 3 | None | None | 0/0 |
| `src/Broiler.Input.Windows/WindowsRawKeyboardReport.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input.Windows/WindowsRawMouseReport.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input/IInputClock.cs` | 10 | 4 | 6 | 4 | Low | Low | 0/0 |
| `src/Broiler.Input/IInputDeviceWatcher.cs` | 2 | 2 | 0 | 2 | None | Low | 0/0 |
| `src/Broiler.Input/IInputDiagnosticSink.cs` | 6 | 4 | 2 | 4 | Low | Low | 0/0 |
| `src/Broiler.Input/IInputProvider.cs` | 3 | 3 | 0 | 3 | None | Low | 0/0 |
| `src/Broiler.Input/InputCapability.cs` | 4 | 2 | 2 | 2 | Low | Medium | 0/0 |
| `src/Broiler.Input/InputDeliveryMetrics.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input/InputDeliveryOptions.cs` | 5 | 2 | 3 | 2 | Low | Medium | 0/0 |
| `src/Broiler.Input/InputDeliveryOverflowPolicy.cs` | 5 | 0 | 5 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input/InputDevice.cs` | 27 | 16 | 11 | 16 | Low | High | 3/3 |
| `src/Broiler.Input/InputDeviceAvailability.cs` | 7 | 0 | 7 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input/InputDeviceChange.cs` | 4 | 1 | 3 | 1 | None | None | 0/0 |
| `src/Broiler.Input/InputDeviceChangeKind.cs` | 5 | 0 | 5 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input/InputDeviceDescriptor.cs` | 8 | 2 | 6 | 2 | Low | Medium | 0/0 |
| `src/Broiler.Input/InputDeviceId.cs` | 5 | 4 | 1 | 4 | Low | Medium | 0/0 |
| `src/Broiler.Input/InputDeviceState.cs` | 11 | 0 | 11 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input/InputDeviceStateChangedEventArgs.cs` | 4 | 1 | 3 | 1 | None | Low | 0/0 |
| `src/Broiler.Input/InputDiagnosticEvent.cs` | 9 | 2 | 7 | 2 | Low | Medium | 0/0 |
| `src/Broiler.Input/InputDiagnosticLevel.cs` | 5 | 0 | 5 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input/InputErrorCategory.cs` | 11 | 0 | 11 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input/InputEventHeader.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.Input/InputEventSource.cs` | 4 | 0 | 4 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input/InputFault.cs` | 7 | 2 | 5 | 2 | None | Low | 0/0 |
| `src/Broiler.Input/InputKind.cs` | 10 | 0 | 10 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input/InputModifiers.cs` | 13 | 0 | 13 | 0 | not assessed | not assessed | 0/0 |
| `src/Broiler.Input/InputPoint.cs` | 3 | 3 | 0 | 3 | None | Low | 0/0 |
| `src/Broiler.Input/InputTimestamp.cs` | 3 | 3 | 0 | 3 | Low | Low | 0/0 |

## 7. Decisions Recorded

No unit in this component carries a decision on its human line. Every one of them reads
`PENDING`.

## 8. Decisions The Code Has Outrun

No unit carries a decision that the code has since moved past.

## 9. Where A Decision Is Required First

The units at the top of the security vocabulary, with the observation that would show each
one wrong and the human line it carries. The set is read from the assessments rather than
written out, so a unit that becomes `High` joins it at the next generation.

- `Broiler.Input.Android.AndroidInputProvider<TDevice,TOptions>` in `src/Broiler.Input.Android/AndroidInputProvider.cs` - Security=High, Spec=none cited, `AA6C04`, PENDING
  - Falsified if: Concurrent RegisterDevice or RemoveDevice calls invoke DeviceChanged outside _gate out of order with _descriptors/_openDevices state, or open devices in _openDevices are leaked when the provider is abandoned without disposal.
- `Broiler.Input.Android.AndroidInputProvider.RegisterDevice(InputDeviceDescriptor)` in `src/Broiler.Input.Android/AndroidInputProvider.cs` - Security=High, Spec=none cited, `9908F4`, PENDING
  - Falsified if: Locking _gate around _descriptors update while invoking DeviceChanged outside the lock allows concurrent RegisterDevice/RemoveDevice calls to reorder event delivery relative to dictionary state.
- `Broiler.Input.Android.AndroidInputProvider.RemoveDevice(InputDeviceId)` in `src/Broiler.Input.Android/AndroidInputProvider.cs` - Security=High, Spec=none cited, `E24FF0`, PENDING
  - Falsified if: Releasing _gate before NotifyRemoved and DeviceChanged allows concurrent RegisterDevice or OpenAsync calls to observe stale removal ordering or miss a newly registered device with the same id.
- `Broiler.Input.Android.AndroidInputProvider.NotifyCaptureLost(string)` in `src/Broiler.Input.Android/AndroidInputProvider.cs` - Security=High, Spec=none cited, `41B5F2`, PENDING
  - Falsified if: Snapshotting _openDevices under _gate and calling NotifyCaptureLost outside the lock can invoke capture-lost on a device being concurrently removed or disposed if state transitions outside the lock.
- `Broiler.Input.Android.AndroidInputProvider.GetDevicesAsync(CancellationToken)` in `src/Broiler.Input.Android/AndroidInputProvider.cs` - Security=High, Spec=none cited, `62D7E0`, PENDING
  - Falsified if: Locking _gate fails to synchronize _descriptors snapshot or throws when GetDevicesAsync contends with concurrent device registration or removal.
- `Broiler.Input.Android.AndroidInputProvider.OpenAsync(InputDeviceDescriptor, TOptions, CancellationToken)` in `src/Broiler.Input.Android/AndroidInputProvider.cs` - Security=High, Spec=none cited, `824BCA`, PENDING
  - Falsified if: Creating the device outside _gate races with RemoveDevice or concurrent OpenAsync, or disposing the raced device inside _gate deadlocks or leaks if CreateDevice partially allocates resources.
- `Broiler.Input.Android.AndroidInputProvider.TryGetOpenDevice(InputDeviceId, out TDevice?)` in `src/Broiler.Input.Android/AndroidInputProvider.cs` - Security=High, Spec=none cited, `5FFFEE`, PENDING
  - Falsified if: Reading device.State and removing disposed entries from _openDevices under _gate races with concurrent disposal or causes lock-reentrancy issues when called from OpenAsync.
- `Broiler.Input.Android.AndroidUptimeInputClock` in `src/Broiler.Input.Android/AndroidUptimeInputClock.cs` - Security=High, Spec=none cited, `70D75D`, PENDING
  - Falsified if: Concurrent calls to Observe or GetTimestamp access _lastObservedUptimeMilliseconds without Interlocked synchronization or allow non-monotonic overwrites.
- `Broiler.Input.Android.AndroidUptimeInputClock.Observe(long)` in `src/Broiler.Input.Android/AndroidUptimeInputClock.cs` - Security=High, Spec=none cited, `325496`, PENDING
  - Falsified if: The CompareExchange loop in Observe updates _lastObservedUptimeMilliseconds non-atomically, uses a stale comparand, or permits a smaller timestamp to overwrite a larger one.
- `Broiler.Input.Android.AndroidUptimeInputClock.GetTimestamp()` in `src/Broiler.Input.Android/AndroidUptimeInputClock.cs` - Security=High, Spec=none cited, `91B6DE`, PENDING
  - Falsified if: GetTimestamp reads _lastObservedUptimeMilliseconds without Interlocked.Read, risking torn 64-bit reads or stale values under concurrent Observe calls.
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=High, Spec=none cited, `8AA4AD`, PENDING
  - Falsified if: The session leaks COM references or races between InterruptCapture and RunCapture cleanup on _sourceReader.
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.Dispose()` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=High, Spec=none cited, `0CA968`, PENDING
  - Falsified if: Disposing fails to tear down the worker or blocks indefinitely while native capture is shutting down.
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.DisposeAsync()` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=High, Spec=none cited, `AE7ED7`, PENDING
  - Falsified if: Async disposal fails to stop the worker or leaves native capture resources unreleased.
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.InterruptCapture()` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=High, Spec=none cited, `D3F95E`, PENDING
  - Falsified if: Flush is invoked on a released or wrong-apartment _sourceReader due to missing lock or lifetime mismatch.
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.RunCapture()` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=Critical, Spec=none cited, `884635`, PENDING
  - Falsified if: Any created COM object or MediaFoundationPlatformScope leaks or is released in an unsafe order on error or shutdown.
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.CreateSourceReaderAttributes()` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=Critical, Spec=none cited, `74BAA4`, PENDING
  - Falsified if: Created IMFAttributes COM reference leaks on SetUINT32 failure or MFCreateAttributes returns an invalid object.
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.NegotiateFormat(IMFSourceReader)` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=Critical, Spec=none cited, `5F3D97`, PENDING
  - Falsified if: An enumerated IMFMediaType COM reference leaks or SetCurrentMediaType fails to apply the matched format.
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.NegotiateDefaultFormat(IMFSourceReader)` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=Critical, Spec=none cited, `A54AAB`, PENDING
  - Falsified if: Any retrieved IMFMediaType COM reference is not released on exception or early return.
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.SelectNativeMediaType(IMFSourceReader, int)` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=Critical, Spec=none cited, `32B470`, PENDING
  - Falsified if: The retrieved IMFMediaType COM reference leaks if SetCurrentMediaType or ReadFormat throws.
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.ReadOneFrame(IMFSourceReader, ref CameraFormat)` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=Critical, Spec=none cited, `92449B`, PENDING
  - Falsified if: Either IMFSample or IMFMediaType COM reference leaks when ReadSample or CaptureSample throws or returns early.
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.CaptureSample(IMFSample, CameraFormat, long, CameraFrameFlags)` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=Critical, Spec=none cited, `6DAA61`, PENDING
  - Falsified if: currentLength is negative causing new byte[] to throw before Unlock, or buffer.Unlock/Release is skipped or Marshal.Copy reads out of bounds.
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.PublishStatistics()` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=High, Spec=none cited, `06FFE7`, PENDING
  - Falsified if: Holding _statisticsGate while invoking _statisticsChanged deadlocks on re-entrant caller callbacks or reports torn metrics.
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=Critical, Spec=none cited, `9E9473`, PENDING
  - Falsified if: COM activate objects, attribute stores, or CoTaskMem native allocations leak during enumeration or device activation.
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator.EnumerateVideoDevices()` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=High, Spec=none cited, `672787`, PENDING
  - Falsified if: Any ActivateEntry or MediaFoundationPlatformScope is not disposed if CreateDescriptor throws.
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator.ActivateMediaSource(InputDeviceDescriptor, out object?, out object?)` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=Critical, Spec=none cited, `81012A`, PENDING
  - Falsified if: mediaSourcePointer or activateObject leaks on partial activation failure, or the wrong device is activated.
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator.EnumerateActivates()` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=Critical, Spec=none cited, `3BBB05`, PENDING
  - Falsified if: Marshal.ReadIntPtr indexes past count, CoTaskMemFree is skipped, or individual IMFActivate pointers in activateArray leak on exception.
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator.TryActivateMediaSourceFromSymbolicLink(string, out IMFMediaSource?, out object?, out InputCameraException?)` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=Critical, Spec=none cited, `E7F047`, PENDING
  - Falsified if: The IMFAttributes COM object or partial IMFMediaSource leaks when MFCreateDeviceSource or attribute setup fails.
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator.SetFrameServerShareMode(IMFAttributes)` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=Critical, Spec=none cited, `4C6433`, PENDING
  - Falsified if: SetUINT32 is called with an invalid GUID or fails to surface an HRESULT error.
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator.GetAllocatedString(IMFAttributes, Guid)` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=Critical, Spec=none cited, `8EB565`, PENDING
  - Falsified if: Unmanaged CoTaskMem string pointer leaks on exception or PtrToStringUni reads an invalid or non-null-terminated pointer.
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator.ActivateEntry` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=High, Spec=none cited, `5BA7DC`, PENDING
  - Falsified if: Dispose is skipped or called after Detach, or ShutdownObject/Release order leaks the COM IMFActivate.
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator.ActivateEntry.Dispose()` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=Critical, Spec=none cited, `445925`, PENDING
  - Falsified if: ShutdownObject throws before WindowsComInterop.Release runs, leaking the IMFActivate COM reference, or double-Dispose releases an already-released RCW.
- `Broiler.Input.Camera.Windows.WindowsCameraInputDevice` in `src/Broiler.Input.Camera.Windows/WindowsCameraInputDevice.cs` - Security=High, Spec=none cited, `6C8C5F`, PENDING
  - Falsified if: Dispose or DisposeAsync or a failed StartAsync leaves _captureSession running or undisposed, or RaiseCapturedFrame races with State transitions causing a CameraFrameLease leak or use-after-dispose.
- `Broiler.Input.Camera.Windows.WindowsCameraInputDevice.StartAsync(CancellationToken)` in `src/Broiler.Input.Camera.Windows/WindowsCameraInputDevice.cs` - Security=High, Spec=none cited, `3FE7C4`, PENDING
  - Falsified if: An exception during or after base.StartAsync or a failed StopAsync rollback leaves the native capture session running or CaptureState inconsistent with State.
- `Broiler.Input.Camera.Windows.WindowsCameraInputDevice.DisposeAsync()` in `src/Broiler.Input.Camera.Windows/WindowsCameraInputDevice.cs` - Security=High, Spec=none cited, `DB4BB9`, PENDING
  - Falsified if: _captureSession.DisposeAsync throws before base.Dispose or concurrent Dispose/DisposeAsync leaves native capture resources undisposed.
- `Broiler.Input.Camera.Windows.WindowsCameraInputDevice.Dispose(bool)` in `src/Broiler.Input.Camera.Windows/WindowsCameraInputDevice.cs` - Security=High, Spec=none cited, `E6EAFC`, PENDING
  - Falsified if: Dispose(bool) skips or throws during _captureSession.Dispose or double-disposes capture session resources when called concurrently with DisposeAsync.
- `Broiler.Input.Camera.Windows.WindowsCameraMediaType` in `src/Broiler.Input.Camera.Windows/WindowsCameraMediaType.cs` - Security=High, Spec=none cited, `F84FA2`, PENDING
  - Falsified if: IMFMediaType/IMFAttributes COM calls misinterpret packed uint32 attributes or CreatePlanes computes plane strides or offsets exceeding byteLength.
- `Broiler.Input.Camera.Windows.WindowsCameraMediaType.ReadFormat(IMFMediaType)` in `src/Broiler.Input.Camera.Windows/WindowsCameraMediaType.cs` - Security=High, Spec=none cited, `BA2657`, PENDING
  - Falsified if: IMFMediaType.GetGUID or GetPackedUInt32Pair fails to validate HRESULTs or checked int casts overflow on oversized frame dimensions or frame rates.
- `Broiler.Input.Camera.Windows.WindowsCameraMediaType.TryGetPackedUInt32Pair(IMFAttributes, ref Guid, out uint, out uint)` in `src/Broiler.Input.Camera.Windows/WindowsCameraMediaType.cs` - Security=High, Spec=none cited, `1828BC`, PENDING
  - Falsified if: IMFAttributes.GetUINT64 COM call returns an unexpected layout or bit-unpacking swaps or truncates the high and low uint32 halves.
- `Broiler.Input.Camera.Windows.WindowsCameraProvider` in `src/Broiler.Input.Camera.Windows/WindowsCameraProvider.cs` - Security=High, Spec=none cited, `72A28D`, PENDING
  - Falsified if: Concurrent RefreshDevicesAsync calls race on the unsynchronized _knownDevices dictionary or OS device enumeration/opening leaks native camera handles.
- `Broiler.Input.Camera.Windows.WindowsCameraProvider.GetDevicesAsync(CancellationToken)` in `src/Broiler.Input.Camera.Windows/WindowsCameraProvider.cs` - Security=High, Spec=none cited, `655987`, PENDING
  - Falsified if: WindowsCameraDeviceEnumerator.EnumerateVideoDevices leaks Media Foundation activation handles or ignores cancellation during OS camera enumeration.
- `Broiler.Input.Camera.Windows.WindowsCameraProvider.RefreshDevicesAsync(CancellationToken)` in `src/Broiler.Input.Camera.Windows/WindowsCameraProvider.cs` - Security=High, Spec=none cited, `D08E9B`, PENDING
  - Falsified if: Concurrent RefreshDevicesAsync calls race on _knownDevices across the GetDevicesAsync await or duplicate device IDs cause ToDictionary to throw.
- `Broiler.Input.Camera.Windows.WindowsCameraProvider.OpenAsync(InputDeviceDescriptor, CameraOpenOptions, CancellationToken)` in `src/Broiler.Input.Camera.Windows/WindowsCameraProvider.cs` - Security=High, Spec=none cited, `626C00`, PENDING
  - Falsified if: Descriptor kind or availability checks are bypassed or WindowsCameraInputDevice construction leaks partial session resources on error.
- `Broiler.Input.Camera.Windows.MediaFoundationPlatformScope` in `src/Broiler.Input.Camera.Windows/WindowsMediaFoundationLifetime.cs` - Security=High, Spec=none cited, `60BE6F`, PENDING
  - Falsified if: MFStartup is not paired with MFShutdown and _comApartment.Dispose on Dispose or constructor failure, leaking Media Foundation or COM initialization counts.
- `Broiler.Input.Camera.Windows.MediaFoundationPlatformScope.MediaFoundationPlatformScope()` in `src/Broiler.Input.Camera.Windows/WindowsMediaFoundationLifetime.cs` - Security=High, Spec=none cited, `879C85`, PENDING
  - Falsified if: MFStartup fails and _comApartment.Dispose is skipped in rollback or incorrect MF_VERSION/MFSTARTUP_NOSOCKET flags corrupt platform initialization.
- `Broiler.Input.Camera.Windows.MediaFoundationPlatformScope.Dispose()` in `src/Broiler.Input.Camera.Windows/WindowsMediaFoundationLifetime.cs` - Security=High, Spec=none cited, `070A74`, PENDING
  - Falsified if: Concurrent Dispose calls race on non-atomic _disposed causing double MFShutdown or _comApartment.Dispose, or an exception leaves _disposed false.
- `Broiler.Input.Camera.CameraFrameLease` in `src/Broiler.Input.Camera/CameraFrameLease.cs` - Security=High, Spec=none cited, `837E30`, PENDING
  - Falsified if: _buffer can be observed as non-null or accessed after Dispose() due to unsynchronized read/write, or _planes retains no bounds validation against _buffer.Length.
- `Broiler.Input.Camera.CameraFrameLease.Memory` in `src/Broiler.Input.Camera/CameraFrameLease.cs` - Security=High, Spec=none cited, `ACF79B`, PENDING
  - Falsified if: Concurrent Dispose() nulling _buffer races with the null-coalescing check and returns a ReadOnlyMemory<byte> after disposal or throws inconsistently.
- `Broiler.Input.Camera.CameraFrameLease.Dispose()` in `src/Broiler.Input.Camera/CameraFrameLease.cs` - Security=High, Spec=none cited, `94DA5E`, PENDING
  - Falsified if: Non-volatile, unsynchronized assignment _buffer = null allows stale non-null reads from Memory/IsDisposed on other threads after Dispose() returns.
- `Broiler.Input.Camera.CameraInputDevice` in `src/Broiler.Input.Camera/CameraInputDevice.cs` - Security=High, Spec=none cited, `4FB729`, PENDING
  - Falsified if: _captureState or NegotiatedFormat transitions race with concurrent RaiseFrameReady/SetCaptureStatistics calls because only _captureStatistics is guarded by _statisticsGate.
- `Broiler.Input.Camera.CameraInputDevice.CaptureStatistics` in `src/Broiler.Input.Camera/CameraInputDevice.cs` - Security=High, Spec=none cited, `64504A`, PENDING
  - Falsified if: Reading CaptureStatistics under _statisticsGate deadlocks if a caller holds _statisticsGate or returns torn state if _captureStatistics contains mutable references.
- `Broiler.Input.Camera.CameraInputDevice.SetCaptureStatistics(CameraCaptureStatistics)` in `src/Broiler.Input.Camera/CameraInputDevice.cs` - Security=High, Spec=none cited, `B639AA`, PENDING
  - Falsified if: Writing _captureStatistics under _statisticsGate fails to serialize against other device state transitions or deadlocks on lock reentrancy.
- `Broiler.Input.Camera.CameraLatestFramePreviewAdapter` in `src/Broiler.Input.Camera/CameraLatestFramePreviewAdapter.cs` - Security=High, Spec=none cited, `087049`, PENDING
  - Falsified if: Locking _gate while calling _device.FrameReady -= OnFrameReady or _latestFrame.Dispose() deadlocks if _device raises FrameReady under an external lock, or leaks a frame if Dispose races before subscription completes.
- `Broiler.Input.Camera.CameraLatestFramePreviewAdapter.TryAcquireLatest(out CameraFrameLease?)` in `src/Broiler.Input.Camera/CameraLatestFramePreviewAdapter.cs` - Security=High, Spec=none cited, `D5EAA5`, PENDING
  - Falsified if: TryAcquireLatest returns a disposed or null-guarded lease incorrectly if _gate synchronization is bypassed, or fails to clear _latestFrame causing double-Dispose.
- `Broiler.Input.Camera.CameraLatestFramePreviewAdapter.Dispose()` in `src/Broiler.Input.Camera/CameraLatestFramePreviewAdapter.cs` - Security=High, Spec=none cited, `D797A6`, PENDING
  - Falsified if: Dispose() holds _gate while unsubscribing _device.FrameReady -= OnFrameReady, risking deadlock if OnFrameReady is invoked synchronously from a thread holding another lock.
- `Broiler.Input.Camera.CameraLatestFramePreviewAdapter.OnFrameReady(CameraFrameReadyEvent)` in `src/Broiler.Input.Camera/CameraLatestFramePreviewAdapter.cs` - Security=High, Spec=none cited, `DA72FC`, PENDING
  - Falsified if: OnFrameReady fails to dispose inputEvent.Frame when _disposed is true or fails to dispose the superseded _latestFrame under _gate, leaking frame buffers.
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardInputDevice` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardInputDevice.cs` - Security=High, Spec=none cited, `372AED`, PENDING
  - Falsified if: Concurrent OpenAsync/CloseAsync/DisposeAsync calls race on _stream without synchronization, risking a leaked LinuxEventDeviceStream handle or starting a read loop on a disposed stream.
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardInputDevice.OpenAsync(CancellationToken)` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardInputDevice.cs` - Security=High, Spec=none cited, `1108C7`, PENDING
  - Falsified if: Uncoordinated concurrent OpenAsync calls can overwrite _stream without disposing the prior LinuxEventDeviceStream handle.
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardInputDevice.StartAsync(CancellationToken)` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardInputDevice.cs` - Security=High, Spec=none cited, `3BC38E`, PENDING
  - Falsified if: _stream is not synchronized or rechecked after awaiting base.StartAsync, allowing CloseAsync or DisposeAsync during the await to dispose and null _stream before LinuxEventDeviceReadLoop starts.
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardInputDevice.CloseAsync(CancellationToken)` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardInputDevice.cs` - Security=High, Spec=none cited, `A99935`, PENDING
  - Falsified if: _stream?.Dispose() and _stream = null are unsynchronized and skipped if _readLoop.StopAsync() throws, potentially leaking the LinuxEventDeviceStream handle.
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardInputDevice.DisposeAsync()` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardInputDevice.cs` - Security=High, Spec=none cited, `F8F694`, PENDING
  - Falsified if: If _readLoop.StopAsync() throws, _stream?.Dispose() is never executed, leaking the LinuxEventDeviceStream handle, and concurrent disposal can double-dispose _stream.
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardInputDevice.Dispose(bool)` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardInputDevice.cs` - Security=High, Spec=none cited, `0B8F47`, PENDING
  - Falsified if: Calling _readLoop.StopAsync().AsTask().GetAwaiter().GetResult() on a SynchronizationContext-bound thread can deadlock, and an exception from StopAsync skips _stream?.Dispose().
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardProvider` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardProvider.cs` - Security=High, Spec=none cited, `F540E9`, PENDING
  - Falsified if: LinuxEvdevDeviceCache or LinuxKeyboardInputDevice returned by OpenAsync leaks device handles or bypasses _options.ValidateRawAccess().
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardProvider.GetDevicesAsync(CancellationToken)` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardProvider.cs` - Security=High, Spec=none cited, `3BDA97`, PENDING
  - Falsified if: _cache.Discover() throws unhandled I/O exceptions, ignores cancellationToken, or returns non-keyboard descriptors.
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardProvider.RefreshDevicesAsync(CancellationToken)` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardProvider.cs` - Security=High, Spec=none cited, `D1C24B`, PENDING
  - Falsified if: _cache.Refresh dispatches DeviceChanged with stale descriptors or skips cancellationToken checks.
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardProvider.OpenAsync(InputDeviceDescriptor, KeyboardOpenOptions, CancellationToken)` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardProvider.cs` - Security=High, Spec=none cited, `EA5205`, PENDING
  - Falsified if: Constructed LinuxKeyboardInputDevice leaks if keyboard.OpenAsync fails or non-keyboard/permission-denied descriptors are accepted.
- `Broiler.Input.Keyboard.Windows.WindowsKeyboardInputDevice` in `src/Broiler.Input.Keyboard.Windows/WindowsKeyboardInputDevice.cs` - Security=High, Spec=none cited, `EF1FB6`, PENDING
  - Falsified if: Pending high-surrogate state corrupts across interleaved messages or WindowNative.GetKeyState/lParam decoding mismatches Win32 ABI.
- `Broiler.Input.Keyboard.Windows.WindowsKeyboardInputDevice.IsKeyDown(int)` in `src/Broiler.Input.Keyboard.Windows/WindowsKeyboardInputDevice.cs` - Security=High, Spec=none cited, `B49EFD`, PENDING
  - Falsified if: Bitmask 0x8000 fails to match WindowNative.GetKeyState short return semantics or P/Invoke signature is wrong.
- `Broiler.Input.Keyboard.Windows.WindowsKeyboardProvider` in `src/Broiler.Input.Keyboard.Windows/WindowsKeyboardProvider.cs` - Security=High, Spec=none cited, `A556D2`, PENDING
  - Falsified if: OpenAsync/OpenDefaultAsync leaks WindowsKeyboardInputDevice on failure or RegisterRawInput passes an invalid HWND/coordinator.
- `Broiler.Input.Keyboard.Windows.WindowsKeyboardProvider.OpenAsync(InputDeviceDescriptor, KeyboardOpenOptions, CancellationToken)` in `src/Broiler.Input.Keyboard.Windows/WindowsKeyboardProvider.cs` - Security=High, Spec=none cited, `6968D5`, PENDING
  - Falsified if: Created WindowsKeyboardInputDevice is leaked if device.OpenAsync throws or cancels before returning.
- `Broiler.Input.Keyboard.Windows.WindowsKeyboardProvider.OpenDefaultAsync(KeyboardOpenOptions?, CancellationToken)` in `src/Broiler.Input.Keyboard.Windows/WindowsKeyboardProvider.cs` - Security=High, Spec=none cited, `06B0F3`, PENDING
  - Falsified if: Created WindowsKeyboardInputDevice is leaked if device.OpenAsync throws or cancels before returning.
- `Broiler.Input.Keyboard.Windows.WindowsKeyboardProvider.RegisterRawInput(IntPtr, WindowsRawInputRegistrationCoordinator, WindowsRawInputRegistrationOptions?)` in `src/Broiler.Input.Keyboard.Windows/WindowsKeyboardProvider.cs` - Security=High, Spec=none cited, `8C1FFB`, PENDING
  - Falsified if: Unvalidated targetWindow HWND or unowned coordinator causes RegisterKeyboard to fail or leak the registration lease.
- `Broiler.Input.Linux.LinuxEvdevDeviceCache` in `src/Broiler.Input.Linux/LinuxEvdevDeviceCache.cs` - Security=High, Spec=none cited, `14DDDC`, PENDING
  - Falsified if: _gate synchronization fails to serialize _devices updates or stale snapshots cause duplicate or missed InputDeviceChange notifications across concurrent Discover/Resolve/Refresh calls.
- `Broiler.Input.Linux.LinuxEvdevDeviceCache.Discover()` in `src/Broiler.Input.Linux/LinuxEvdevDeviceCache.cs` - Security=High, Spec=none cited, `05B6B6`, PENDING
  - Falsified if: Discover overwrites _devices under _gate with an out-of-order snapshot if concurrent Discover calls complete out of sequence or throw on duplicate InputDeviceId keys.
- `Broiler.Input.Linux.LinuxEvdevDeviceCache.Resolve(InputDeviceId)` in `src/Broiler.Input.Linux/LinuxEvdevDeviceCache.cs` - Security=High, Spec=none cited, `A07164`, PENDING
  - Falsified if: Lock-drop between the initial _devices check, Discover(), and the second lookup allows another thread's Discover() or stale cache state to miss or return an outdated device.
- `Broiler.Input.Linux.LinuxEvdevDeviceCache.Refresh(IInputClock, Action<InputDeviceChange>)` in `src/Broiler.Input.Linux/LinuxEvdevDeviceCache.cs` - Security=High, Spec=none cited, `507981`, PENDING
  - Falsified if: Concurrent Refresh or Discover calls between reading previous under _gate and calling Discover() cause lost or duplicated Added/Changed/Removed notifications.
- `Broiler.Input.Linux.LinuxEvdevDeviceDiscovery` in `src/Broiler.Input.Linux/LinuxEvdevDeviceDiscovery.cs` - Security=High, Spec=none cited, `D911A0`, PENDING
  - Falsified if: Enumeration opens an unclosed device file stream or fails to filter/sanitize sysfs event device entries, leaking handles or misclassifying non-evdev nodes.
- `Broiler.Input.Linux.LinuxEvdevDeviceDiscovery.Discover(LinuxEvdevDeviceKind, LinuxEvdevProviderOptions?)` in `src/Broiler.Input.Linux/LinuxEvdevDeviceDiscovery.cs` - Security=High, Spec=none cited, `53249D`, PENDING
  - Falsified if: GetEventDevicePaths returns non-event paths or sysfs/device name mismatches allow an unrelated device node to be reported as an input device.
- `Broiler.Input.Linux.LinuxEvdevDeviceDiscovery.GetAvailability(string)` in `src/Broiler.Input.Linux/LinuxEvdevDeviceDiscovery.cs` - Security=High, Spec=none cited, `434B7C`, PENDING
  - Falsified if: File.Open fails to dispose the FileStream on an unexpected exception or blocks indefinitely when probing an event device node.
- `Broiler.Input.Linux.LinuxEventDeviceAccessProbe` in `src/Broiler.Input.Linux/LinuxEventDeviceAccessProbe.cs` - Security=High, Spec=none cited, `A2BF02`, PENDING
  - Falsified if: Probing fails to close an opened event device FileStream or misreports unreadable/missing device nodes as available.
- `Broiler.Input.Linux.LinuxEventDeviceAccessProbe.GetEventDevicePaths(string)` in `src/Broiler.Input.Linux/LinuxEventDeviceAccessProbe.cs` - Security=High, Spec=none cited, `9D932A`, PENDING
  - Falsified if: Directory.EnumerateFiles matches non-device files or throws an unhandled PathTooLongException/SecurityException for malformed inputDirectory values.
- `Broiler.Input.Linux.LinuxEventDeviceAccessProbe.CheckEventDeviceAccess(string)` in `src/Broiler.Input.Linux/LinuxEventDeviceAccessProbe.cs` - Security=High, Spec=none cited, `0F219C`, PENDING
  - Falsified if: CheckEventDeviceAccess reports ReadableEventDeviceCount > 0 when devices cannot be read or leaks open handles across device iterations.
- `Broiler.Input.Linux.LinuxEventDeviceAccessProbe.CanOpenForRead(string)` in `src/Broiler.Input.Linux/LinuxEventDeviceAccessProbe.cs` - Security=High, Spec=none cited, `3F11D3`, PENDING
  - Falsified if: File.Open fails to dispose the FileStream on unexpected exceptions or blocks when opening a non-seekable device node.
- `Broiler.Input.Linux.LinuxEventDeviceReadLoop` in `src/Broiler.Input.Linux/LinuxEventDeviceReadLoop.cs` - Security=High, Spec=none cited, `DC405A`, PENDING
  - Falsified if: Buffer length/offset arithmetic in pending/readBuffer overflows or drops partial evdev frames, or Poll/Read fails to handle EINTR/EAGAIN/fd closure cleanly.
- `Broiler.Input.Linux.LinuxEventDeviceReadLoop.Run(Action<LinuxInputEvent>, Action<InputFault>, CancellationToken)` in `src/Broiler.Input.Linux/LinuxEventDeviceReadLoop.cs` - Security=High, Spec=none cited, `3C0564`, PENDING
  - Falsified if: Buffer sizing for pending does not accommodate partial trailing bytes across reads, or loop continues after a fatal PollOnce/ReadAvailable failure.
- `Broiler.Input.Linux.LinuxEventDeviceReadLoop.PollOnce(CancellationToken, Action<InputFault>)` in `src/Broiler.Input.Linux/LinuxEventDeviceReadLoop.cs` - Security=High, Spec=none cited, `21D038`, PENDING
  - Falsified if: Poll passes an invalid or disposed FileDescriptor, mishandles EINTR/error revents, or reads stale GetLastPInvokeError values.
- `Broiler.Input.Linux.LinuxEventDeviceReadLoop.ReadAvailable(byte[], byte[], ref int, Action<LinuxInputEvent>, Action<InputFault>, CancellationToken)` in `src/Broiler.Input.Linux/LinuxEventDeviceReadLoop.cs` - Security=High, Spec=none cited, `DEAC39`, PENDING
  - Falsified if: checked((int)read) overflows, pendingLength + byteCount exceeds pending.Length and discards valid bytes without resyncing, or Read mishandles EAGAIN/EINTR/EOF.
- `Broiler.Input.Linux.LinuxEventDeviceReadLoop.DispatchParsedEvents(byte[], ref int, Action<LinuxInputEvent>, Action<InputFault>, CancellationToken)` in `src/Broiler.Input.Linux/LinuxEventDeviceReadLoop.cs` - Security=High, Spec=none cited, `F54C60`, PENDING
  - Falsified if: Span offset/length calculation goes out of range, consumed == 0 causes an infinite loop, or Buffer.BlockCopy corrupts trailing partial event bytes.
- `Broiler.Input.Linux.LinuxEventDeviceStream` in `src/Broiler.Input.Linux/LinuxEventDeviceStream.cs` - Security=High, Spec=none cited, `7149C8`, PENDING
  - Falsified if: Concurrent Dispose and FileDescriptor access races on _disposed or DangerousGetHandle without AddRef, or Open leaks fd if SafeFileHandle construction throws.
- `Broiler.Input.Linux.LinuxEventDeviceStream.FileDescriptor` in `src/Broiler.Input.Linux/LinuxEventDeviceStream.cs` - Security=High, Spec=none cited, `E872A2`, PENDING
  - Falsified if: DangerousGetHandle returns an invalidated fd concurrently with Dispose because no reference counting (DangerousAddRef) or synchronization protects _handle.
- `Broiler.Input.Linux.LinuxEventDeviceStream.TryGetAbsoluteAxis(ushort, out int, out int, out int)` in `src/Broiler.Input.Linux/LinuxEventDeviceStream.cs` - Security=High, Spec=none cited, `1C36E8`, PENDING
  - Falsified if: FileDescriptor is closed between the _disposed check and TryGetAbsInfo ioctl call, causing use of an invalid or recycled fd.
- `Broiler.Input.Linux.LinuxEventDeviceStream.Open(string, string?)` in `src/Broiler.Input.Linux/LinuxEventDeviceStream.cs` - Security=High, Spec=none cited, `259637`, PENDING
  - Falsified if: An exception between LinuxNativeMethods.Open returning fd >= 0 and SafeFileHandle ownership assignment leaks the raw file descriptor.
- `Broiler.Input.Linux.LinuxEventDeviceStream.Dispose()` in `src/Broiler.Input.Linux/LinuxEventDeviceStream.cs` - Security=High, Spec=none cited, `0EF926`, PENDING
  - Falsified if: Non-atomic _disposed check/assignment allows double-dispose races or premature handle closure while FileDescriptor callers are executing.
- `Broiler.Input.Linux.LinuxInputEventParser` in `src/Broiler.Input.Linux/LinuxInputEventParser.cs` - Security=High, Spec=none cited, `F30385`, PENDING
  - Falsified if: TryRead64 or ReadAll64 reads out of bounds, misaligns 64-bit input_event field offsets (0/8/16/18/20), or fails to advance bytesConsumed by InputEvent64Size (24).
- `Broiler.Input.Linux.LinuxInputEventParser.TryRead64(ReadOnlySpan<byte>, out LinuxInputEvent, out int)` in `src/Broiler.Input.Linux/LinuxInputEventParser.cs` - Security=High, Spec=none cited, `07DD73`, PENDING
  - Falsified if: Length check allows fewer than 24 bytes, field slice offsets or endianness diverge from 64-bit Linux struct input_event, or timestamp arithmetic overflows.
- `Broiler.Input.Linux.LinuxInputEventParser.ReadAll64(ReadOnlySpan<byte>, ICollection<LinuxInputEvent>)` in `src/Broiler.Input.Linux/LinuxInputEventParser.cs` - Security=High, Spec=none cited, `64AE4F`, PENDING
  - Falsified if: Loop fails to advance consumed by eventSize on every iteration, causing an infinite loop or out-of-range span slice.
- `Broiler.Input.Linux.LinuxReadLoopSession` in `src/Broiler.Input.Linux/LinuxReadLoopSession.cs` - Security=High, Spec=none cited, `3B8A05`, PENDING
  - Falsified if: Concurrent Start and StopAsync calls race on _task or _cancellation, _cancellation is disposed while accessed, or StopAsync deadlocks when invoked from inside the read loop thread.
- `Broiler.Input.Linux.LinuxReadLoopSession.Start(Action<CancellationToken>, CancellationToken)` in `src/Broiler.Input.Linux/LinuxReadLoopSession.cs` - Security=High, Spec=none cited, `A54C22`, PENDING
  - Falsified if: _gate fails to prevent concurrent Start calls from overwriting _task or _cancellation, or cancellation.Dispose() runs while run(cancellation.Token) or StopAsync still uses it.
- `Broiler.Input.Linux.LinuxReadLoopSession.StopAsync()` in `src/Broiler.Input.Linux/LinuxReadLoopSession.cs` - Security=High, Spec=none cited, `B3E7B1`, PENDING
  - Falsified if: _cancellation?.Cancel() is invoked after disposal or _executing == this fails to detect reentrant StopAsync from the loop thread, causing a deadlock.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=Critical, Spec=none cited, `6A20EB`, PENDING
  - Falsified if: Win32 _eventHandle, CoTaskMemFree(mixFormatPointer), or COM references (IMMDevice, IAudioClient, IAudioCaptureClient) leak on error/stop, or _eventHandle races between InterruptCapture and RunCapture cleanup.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.Dispose()` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=High, Spec=none cited, `0CA968`, PENDING
  - Falsified if: _worker.Dispose() returns before the capture loop terminates and releases native WASAPI/event handle resources.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.DisposeAsync()` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=High, Spec=none cited, `AE7ED7`, PENDING
  - Falsified if: _worker.DisposeAsync() completes before the capture loop terminates and releases native WASAPI/event handle resources.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.InterruptCapture()` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=High, Spec=none cited, `BB67A7`, PENDING
  - Falsified if: WindowsWasapiNative.SetEvent is called on an invalid or closed _eventHandle due to missing synchronization with RunCapture's CloseHandle cleanup.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.RunCapture()` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=Critical, Spec=none cited, `4C928E`, PENDING
  - Falsified if: Any failure path leaks _eventHandle, mixFormatPointer (CoTaskMemFree), or COM objects (captureClient, audioClient, endpoint, enumerator), or WaitForSingleObject fails to wake on stop.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.ActivateAudioClient(IMMDevice, out object?)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=Critical, Spec=none cited, `310ED2`, PENDING
  - Falsified if: endpoint.Activate outputs a non-zero COM interface pointer that leaks when WindowsComInterop.Wrap<IAudioClient> returns null or throws.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.GetMixFormat(IAudioClient, out IntPtr)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=Critical, Spec=none cited, `983FF4`, PENDING
  - Falsified if: Marshal.PtrToStructure reads past the native WaveFormat allocation when FormatTag is WaveFormatExtensible, or formatPointer leaks on exception.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.ReadAvailablePackets(IAudioCaptureClient, MicrophoneFormat)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=Critical, Spec=none cited, `311EB8`, PENDING
  - Falsified if: IAudioCaptureClient.GetBuffer succeeds and ReleaseBuffer(framesToRead) is skipped or given a mismatched frame count, or AUDCLNT_E_DEVICE_INVALIDATED is mishandled.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.CapturePacket(IntPtr, uint, AudioClientBufferFlags, ulong, ulong, MicrophoneFormat)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=Critical, Spec=none cited, `5378DF`, PENDING
  - Falsified if: checked((int)framesToRead * format.BytesPerFrame) overflows or exceeds the native WASAPI buffer length behind data during Marshal.Copy.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.PublishStatistics()` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=High, Spec=none cited, `C7D75D`, PENDING
  - Falsified if: Invoking _statisticsChanged while holding _statisticsGate deadlocks on reentrant calls or reads inconsistent snapshot metrics against atomic counters.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneEndpointEnumerator` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` - Security=Critical, Spec=none cited, `2703DC`, PENDING
  - Falsified if: If any COM interface, PropVariant, or CoTaskMem string pointer fails to be released or freed on an exception path, or if COM interop marshaling mismatches native WASAPI signatures.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneEndpointEnumerator.EnumerateCaptureDevices()` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` - Security=High, Spec=none cited, `A2101F`, PENDING
  - Falsified if: If collection or device COM references leak on failure or count exceeds int.MaxValue causing a negative capacity ArgumentOutOfRangeException.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneEndpointEnumerator.TryGetDefaultCaptureDevice(MicrophoneEndpointRole)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` - Security=High, Spec=none cited, `EBF2C2`, PENDING
  - Falsified if: If device or enumeratorObject COM references fail to be released on error paths or E_NOTFOUND handling masks an unexpected COM failure.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneEndpointEnumerator.GetDevice(InputDeviceDescriptor, MicrophoneEndpointRole, out object?)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` - Security=High, Spec=none cited, `A746BA`, PENDING
  - Falsified if: If GetDefaultAudioEndpoint or GetDevice throws after CreateEnumerator succeeds without the caller releasing enumeratorObject, leaking the COM enumerator.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneEndpointEnumerator.CreateEnumerator(out object?)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` - Security=Critical, Spec=none cited, `9FFB1A`, PENDING
  - Falsified if: If CoCreateInstance returns a non-zero pointer that WindowsComInterop.Wrap fails to wrap without releasing enumeratorPointer, leaking the native COM reference.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneEndpointEnumerator.GetDefaultEndpointIds(IMMDeviceEnumerator)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` - Security=High, Spec=none cited, `B21B78`, PENDING
  - Falsified if: If GetDefaultAudioEndpoint returns a non-null COM reference when HRESULT < 0 or succeeds with a null endpoint causing GetDeviceId to dereference null.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneEndpointEnumerator.GetDeviceId(IMMDevice)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` - Security=Critical, Spec=none cited, `084236`, PENDING
  - Falsified if: If device.GetId leaves id non-zero on failure without freeing or if id is not a null-terminated UTF-16 string causing Marshal.PtrToStringUni to read out of bounds.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneEndpointEnumerator.GetFriendlyName(IMMDevice)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` - Security=Critical, Spec=none cited, `FA7743`, PENDING
  - Falsified if: If PropVariant.ValueType is zero while holding native resources or PointerValue is invalid or non-null-terminated for PropVariantString, causing a PropVariantClear leak or invalid read.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneInputDevice` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneInputDevice.cs` - Security=High, Spec=none cited, `44CD5C`, PENDING
  - Falsified if: If concurrent StartAsync, StopAsync, CloseAsync, or Dispose calls race on State or _captureSession lifecycle, or if DisposeAsync fails to suppress finalization and complete cleanup.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneInputDevice.DisposeAsync()` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneInputDevice.cs` - Security=High, Spec=none cited, `DB4BB9`, PENDING
  - Falsified if: If _captureSession.DisposeAsync throws before base.Dispose(true) runs, or if concurrent DisposeAsync and Dispose(bool) double-dispose underlying resources.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneInputDevice.Dispose(bool)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneInputDevice.cs` - Security=High, Spec=none cited, `E6EAFC`, PENDING
  - Falsified if: If _captureSession.Dispose throws preventing base.Dispose from running, or if Dispose(bool) runs concurrently with DisposeAsync.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneProvider` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneProvider.cs` - Security=High, Spec=none cited, `42C5E9`, PENDING
  - Falsified if: If concurrent RefreshDevicesAsync calls mutate _knownDevices and _knownDefaults without synchronization, or if device opening fails to validate live OS state.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneProvider.GetDevicesAsync(CancellationToken)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneProvider.cs` - Security=High, Spec=none cited, `EF611A`, PENDING
  - Falsified if: If cancellation is ignored during synchronous EnumerateCaptureDevices execution or COM enumeration throws an unhandled non-InputMicrophoneException.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneProvider.RefreshDevicesAsync(CancellationToken)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneProvider.cs` - Security=High, Spec=none cited, `8EE1DC`, PENDING
  - Falsified if: If concurrent RefreshDevicesAsync calls race on _knownDevices and _knownDefaults across the await boundary, or if duplicate device IDs cause ToDictionary to throw.
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneProvider.OpenAsync(InputDeviceDescriptor, MicrophoneOpenOptions, CancellationToken)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneProvider.cs` - Security=High, Spec=none cited, `BA3590`, PENDING
  - Falsified if: If validation accepts a non-microphone or unavailable descriptor, or if stale descriptor availability allows opening a removed or inaccessible endpoint.
- `Broiler.Input.Microphone.MicrophoneBufferLease` in `src/Broiler.Input.Microphone/MicrophoneBufferLease.cs` - Security=High, Spec=none cited, `AB7A07`, PENDING
  - Falsified if: Concurrent access to Memory and Dispose() races on _buffer without synchronization, or caller mutates the passed byte[] while Memory is exposed.
- `Broiler.Input.Microphone.MicrophoneBufferLease.Memory` in `src/Broiler.Input.Microphone/MicrophoneBufferLease.cs` - Security=High, Spec=none cited, `B745AB`, PENDING
  - Falsified if: Reading Memory concurrently with Dispose() races on _buffer and can return a ReadOnlyMemory<byte> backed by a disposed buffer or throw unexpectedly.
- `Broiler.Input.Microphone.MicrophoneBufferLease.Dispose()` in `src/Broiler.Input.Microphone/MicrophoneBufferLease.cs` - Security=High, Spec=none cited, `94DA5E`, PENDING
  - Falsified if: Dispose() clears _buffer without Volatile or lock synchronization, allowing concurrent Memory reads to observe a stale buffer reference.
- `Broiler.Input.Microphone.MicrophoneInputDevice` in `src/Broiler.Input.Microphone/MicrophoneInputDevice.cs` - Security=High, Spec=none cited, `3E3CF1`, PENDING
  - Falsified if: _captureState is read and written in TransitionCaptureTo without synchronization while _statisticsGate only guards _captureStatistics, allowing concurrent state transition races.
- `Broiler.Input.Microphone.MicrophoneInputDevice.CaptureStatistics` in `src/Broiler.Input.Microphone/MicrophoneInputDevice.cs` - Security=High, Spec=none cited, `D9BDAE`, PENDING
  - Falsified if: Lock acquisition on _statisticsGate fails to serialize _captureStatistics reads against concurrent SetCaptureStatistics writes.
- `Broiler.Input.Microphone.MicrophoneInputDevice.SetCaptureStatistics(MicrophoneCaptureStatistics)` in `src/Broiler.Input.Microphone/MicrophoneInputDevice.cs` - Security=High, Spec=none cited, `BBED29`, PENDING
  - Falsified if: Lock acquisition on _statisticsGate fails to serialize _captureStatistics writes against concurrent CaptureStatistics reads.
- `Broiler.Input.Mouse.Linux.LinuxMouseInputDevice` in `src/Broiler.Input.Mouse.Linux/LinuxMouseInputDevice.cs` - Security=High, Spec=none cited, `C6D3EC`, PENDING
  - Falsified if: _stream or _readLoop is leaked, double-disposed, or accessed concurrently without synchronization across OpenAsync, StartAsync, CloseAsync, and Dispose/DisposeAsync.
- `Broiler.Input.Mouse.Linux.LinuxMouseInputDevice.OpenAsync(CancellationToken)` in `src/Broiler.Input.Mouse.Linux/LinuxMouseInputDevice.cs` - Security=High, Spec=none cited, `C16456`, PENDING
  - Falsified if: LinuxEventDeviceStream.Open succeeds but a subsequent failure in base.OpenAsync or CreateTranslator fails to dispose stream, or OpenAsync races with CloseAsync/Dispose leaving _stream leaked.
- `Broiler.Input.Mouse.Linux.LinuxMouseInputDevice.StartAsync(CancellationToken)` in `src/Broiler.Input.Mouse.Linux/LinuxMouseInputDevice.cs` - Security=High, Spec=none cited, `74AC0D`, PENDING
  - Falsified if: _readLoop.Start is invoked while _stream is closed or disposed concurrently, or base.StartAsync leaves device state inconsistent with the background read loop.
- `Broiler.Input.Mouse.Linux.LinuxMouseInputDevice.CloseAsync(CancellationToken)` in `src/Broiler.Input.Mouse.Linux/LinuxMouseInputDevice.cs` - Security=High, Spec=none cited, `A99935`, PENDING
  - Falsified if: _stream is not disposed or nulled after _readLoop.StopAsync(), or concurrent CloseAsync/Dispose calls access _stream unsafely.
- `Broiler.Input.Mouse.Linux.LinuxMouseInputDevice.DisposeAsync()` in `src/Broiler.Input.Mouse.Linux/LinuxMouseInputDevice.cs` - Security=High, Spec=none cited, `F8F694`, PENDING
  - Falsified if: _readLoop.StopAsync() fails to complete before _stream is disposed or _stream is leaked or double-disposed on concurrent disposal.
- `Broiler.Input.Mouse.Linux.LinuxMouseInputDevice.Dispose(bool)` in `src/Broiler.Input.Mouse.Linux/LinuxMouseInputDevice.cs` - Security=High, Spec=none cited, `0B8F47`, PENDING
  - Falsified if: _readLoop.StopAsync().AsTask().GetAwaiter().GetResult() deadlocks on a synchronization context or _stream is not disposed before base.Dispose.
- `Broiler.Input.Mouse.Linux.LinuxMouseProvider` in `src/Broiler.Input.Mouse.Linux/LinuxMouseProvider.cs` - Security=High, Spec=none cited, `C6063E`, PENDING
  - Falsified if: _cache device enumeration/resolution races with RefreshDevicesAsync or OpenAsync fails to enforce access, kind, and permission checks before opening an OS device.
- `Broiler.Input.Mouse.Linux.LinuxMouseProvider.GetDevicesAsync(CancellationToken)` in `src/Broiler.Input.Mouse.Linux/LinuxMouseProvider.cs` - Security=High, Spec=none cited, `3BDA97`, PENDING
  - Falsified if: _cache.Discover() returns stale or invalid OS device descriptors or fails to honor cancellationToken before enumeration.
- `Broiler.Input.Mouse.Linux.LinuxMouseProvider.RefreshDevicesAsync(CancellationToken)` in `src/Broiler.Input.Mouse.Linux/LinuxMouseProvider.cs` - Security=High, Spec=none cited, `D1C24B`, PENDING
  - Falsified if: _cache.Refresh mutates the device cache concurrently with Discover/Resolve or dispatches inconsistent DeviceChanged events.
- `Broiler.Input.Mouse.Linux.LinuxMouseProvider.OpenAsync(InputDeviceDescriptor, MouseOpenOptions, CancellationToken)` in `src/Broiler.Input.Mouse.Linux/LinuxMouseProvider.cs` - Security=High, Spec=none cited, `767E4B`, PENDING
  - Falsified if: OpenAsync bypasses _options.ValidateRawAccess(), kind or permission checks, or leaks an opened LinuxMouseInputDevice if initialization fails.
- `Broiler.Input.Mouse.Windows.WindowsMouseInputDevice.WheelPositionFromLParam(in WindowsInputMessage, WindowsMouseMessageOptions)` in `src/Broiler.Input.Mouse.Windows/WindowsMouseInputDevice.cs` - Security=High, Spec=none cited, `046D19`, PENDING
  - Falsified if: WindowNative.ScreenToClient returns false on an invalid or destroyed message.Hwnd and the method silently falls back to screen coordinates under client coordinate-space metadata.
- `Broiler.Input.Mouse.Windows.WindowsMouseProvider` in `src/Broiler.Input.Mouse.Windows/WindowsMouseProvider.cs` - Security=High, Spec=none cited, `810A08`, PENDING
  - Falsified if: BeginMouseLeaveTracking passes an invalid HWND or mismatched TRACKMOUSEEVENT size to TrackMouseEvent, or OpenAsync/OpenDefaultAsync leaks a newly created WindowsMouseInputDevice if opening fails.
- `Broiler.Input.Mouse.Windows.WindowsMouseProvider.OpenAsync(InputDeviceDescriptor, MouseOpenOptions, CancellationToken)` in `src/Broiler.Input.Mouse.Windows/WindowsMouseProvider.cs` - Security=High, Spec=none cited, `E0CB93`, PENDING
  - Falsified if: If device.OpenAsync throws after CreateDevice constructs the WindowsMouseInputDevice, the created device is not disposed before propagating the exception.
- `Broiler.Input.Mouse.Windows.WindowsMouseProvider.OpenDefaultAsync(MouseOpenOptions?, CancellationToken)` in `src/Broiler.Input.Mouse.Windows/WindowsMouseProvider.cs` - Security=High, Spec=none cited, `A86E49`, PENDING
  - Falsified if: If device.OpenAsync throws after CreateDevice constructs the default WindowsMouseInputDevice, the created device is not disposed before propagating the exception.
- `Broiler.Input.Mouse.Windows.WindowsMouseProvider.RegisterRawInput(IntPtr, WindowsRawInputRegistrationCoordinator, WindowsRawInputRegistrationOptions?)` in `src/Broiler.Input.Mouse.Windows/WindowsMouseProvider.cs` - Security=High, Spec=none cited, `74A91F`, PENDING
  - Falsified if: targetWindow is passed directly to coordinator.RegisterMouse without checking for IntPtr.Zero, or the returned WindowsRawInputRegistrationLease is leaked if not disposed by the caller.
- `Broiler.Input.Mouse.Windows.WindowsMouseProvider.BeginMouseLeaveTracking(IntPtr)` in `src/Broiler.Input.Mouse.Windows/WindowsMouseProvider.cs` - Security=High, Spec=none cited, `20EB53`, PENDING
  - Falsified if: WindowNative.TRACKMOUSEEVENT layout or CbSize from Marshal.SizeOf mismatches Win32 TrackMouseEvent expectations, or targetWindow is an invalid HWND causing TrackMouseEvent to fail.
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, Spec=none cited, `4008CF`, PENDING
  - Falsified if: State and CaptureState checks and SetNegotiatedFormat run outside _gate while DeliverScannedPage dispatches toDeliver after releasing _gate without disposing it on exception or concurrent stop.
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.StartAsync(CancellationToken)` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, Spec=none cited, `E30AF6`, PENDING
  - Falsified if: State check, SetNegotiatedFormat, and TransitionCaptureTo run outside _gate across await base.StartAsync, allowing concurrent lifecycle calls to race on capture state and reset counters.
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.StopAsync(CancellationToken)` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, Spec=none cited, `1E83AB`, PENDING
  - Falsified if: State and CaptureState checks and TransitionCaptureTo occur outside _gate across await base.StopAsync, allowing concurrent page delivery or stop calls to race with queue clearing.
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.CloseAsync(CancellationToken)` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, Spec=none cited, `3A23C3`, PENDING
  - Falsified if: _gate is released before await base.CloseAsync and TransitionCaptureTo, allowing concurrent DeliverScannedPage calls to enqueue or dispatch a lease during close.
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.DeliverScannedPage(byte[], int, int, ScannerFormat?, IEnumerable<ScannerImagePlane>?, ScannerPageFlags, ScannerRotation, ScannerColorSpace, long)` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, Spec=none cited, `475C45`, PENDING
  - Falsified if: CanDeliverInput and CaptureState are checked outside _gate and toDeliver is passed to RaisePageReady after releasing _gate without disposing toDeliver if RaisePageReady throws or the device stops concurrently.
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.ReportFault(ScannerFaultCode, string, InputErrorCategory)` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, Spec=none cited, `D59B7A`, PENDING
  - Falsified if: _gate is released after ClearQueueLocked before MarkCaptureInvalidated or MarkCaptureFaulted, allowing concurrent DeliverScannedPage calls to deliver pages before the fault state transition takes effect.
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.IAndroidInputDevice.NotifyRemoved(InputFault)` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, Spec=none cited, `64EA1C`, PENDING
  - Falsified if: _gate is released after ClearQueueLocked before MarkCaptureInvalidated, allowing concurrent page delivery to race with device removal invalidation.
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.IAndroidInputDevice.NotifyCaptureLost(string)` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, Spec=none cited, `0AD6D1`, PENDING
  - Falsified if: CaptureState is checked outside _gate and _gate is released before MarkCaptureFaulted, allowing concurrent page delivery or state transitions to race with capture-lost queue cleanup.
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.ClearQueueLocked()` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, Spec=none cited, `BD68A3`, PENDING
  - Falsified if: _queue is drained and leases are disposed without asserting _gate.IsHeldByCurrentThread, so calling ClearQueueLocked unlocked can corrupt _queue or double-dispose ScannerPageLease instances.
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.PublishStatisticsLocked()` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, Spec=none cited, `9AD3B9`, PENDING
  - Falsified if: Shared statistics counters and _queue.Count are read without asserting _gate.IsHeldByCurrentThread, so calling PublishStatisticsLocked unlocked produces torn statistics snapshots.
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=Critical, Spec=none cited, `CF590E`, PENDING
  - Falsified if: NativeSane.LinuxSaneNative interop calls, unsafe pointer pinning, or Marshal pointer/struct/UTF-8 operations mismatch sane/sane.h ABI, dereference invalid pointers, or leak CoTaskMem/SANE handles
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.Init(out int)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=High, Spec=none cited, `0BDF03`, PENDING
  - Falsified if: NativeSane.LinuxSaneNative.Init fails to initialize libsane state or misses non-DllNotFoundException native load failures
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.Exit()` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=High, Spec=none cited, `5C9352`, PENDING
  - Falsified if: NativeSane.LinuxSaneNative.Exit is called when libsane is still in use by active handles or throws unexpected native exceptions
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.GetDevices(bool, out IReadOnlyList<SaneDeviceInfo>)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=Critical, Spec=none cited, `E2106C`, PENDING
  - Falsified if: sane_get_devices returns a non-NULL-terminated device_list array or invalid SANE_Device pointers causing out-of-bounds Marshal.ReadIntPtr or PtrToStructure reads
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.Open(string, out IntPtr)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=High, Spec=none cited, `011B12`, PENDING
  - Falsified if: Opened handle returned by NativeSane.LinuxSaneNative.Open is not paired with Close(handle) or fails to zero handle on error
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.Close(IntPtr)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=High, Spec=none cited, `CD8AFD`, PENDING
  - Falsified if: Close is invoked with a dangling or double-freed non-zero SANE handle or throws DllNotFoundException if libsane is absent
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.TrySetStringOption(IntPtr, string, string)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=Critical, Spec=none cited, `6B45FF`, PENDING
  - Falsified if: CoTaskMemUTF8 buffer allocated for value is smaller than descriptor.Size when sane_control_option writes back into value, or utf8 is not freed on exception
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.TrySetIntOrFixedOption(IntPtr, string, double)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=Critical, Spec=none cited, `EFC6B3`, PENDING
  - Falsified if: descriptor.Size is greater than sizeof(int) so ControlOption reads or writes past stack variable rawValue, or fixed-point scaling overflows int
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.GetParameters(IntPtr, out SaneParameters)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=High, Spec=none cited, `F0C4AA`, PENDING
  - Falsified if: NativeSane.SaneParameters layout or enum values diverge from SANE_Parameters in sane/sane.h or output is used when status != Good
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.Start(IntPtr)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=High, Spec=none cited, `8AA05D`, PENDING
  - Falsified if: Start is invoked with an invalid or closed handle or fails to propagate SANE status errors before Read
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.Read(IntPtr, Span<byte>, out int)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=Critical, Spec=none cited, `9341E5`, PENDING
  - Falsified if: sane_read writes more than buffer.Length bytes at pinned ptr or sets bytesRead outside 0..buffer.Length
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.Cancel(IntPtr)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=High, Spec=none cited, `40252B`, PENDING
  - Falsified if: Cancel is called on an invalid or closed handle or violates libsane thread-safety requirements for sane_cancel
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.TryFindOption(IntPtr, string, out int, out NativeSane.SaneOptionDescriptor)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=Critical, Spec=none cited, `94B560`, PENDING
  - Falsified if: Option 0 size is not sizeof(int) when reading count, GetOptionDescriptor returns an invalid pointer, or SaneOptionDescriptor layout mismatches SANE_Option_Descriptor
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, Spec=none cited, `225281`, PENDING
  - Falsified if: Fails if the native SANE handle or SANE subsystem is leaked or double-closed, or if concurrent lifecycle calls race on _handle or _captureTask.
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.OpenAsync(CancellationToken)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, Spec=none cited, `151570`, PENDING
  - Falsified if: Fails if _interop.Open fails or is cancelled after _saneInitialized is set and CloseNativeHandle leaves the handle or SANE init state inconsistent, or if concurrent OpenAsync calls race on _handle.
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.StartAsync(CancellationToken)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, Spec=none cited, `056B45`, PENDING
  - Falsified if: Fails if StartAsync is called concurrently or if base.StartAsync throws after TransitionCaptureTo without resetting capture state, or if _sessionCts leaks when overwritten under _gate.
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.DisposeAsync()` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, Spec=none cited, `70ECDE`, PENDING
  - Falsified if: Fails if StopCaptureTaskAsync throws before CloseNativeHandle executes, leaking the native SANE handle or SANE subsystem initialization.
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.Dispose(bool)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, Spec=none cited, `3B25A7`, PENDING
  - Falsified if: Fails if StopCaptureTaskAsync synchronously blocked via GetAwaiter().GetResult() deadlocks or throws before CloseNativeHandle releases the native SANE handle, or if unmanaged handle cleanup is skipped when disposing is false.
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.RunCaptureSession(IntPtr, ScannerFormat, CancellationToken)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, Spec=none cited, `19F2A4`, PENDING
  - Falsified if: Fails if handle is closed concurrently via CloseNativeHandle before finally calls _interop.Cancel(handle), or if an unhandled exception in DrainQueue/ClearQueue leaves leases or capture state inconsistent.
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.ReadPageBytes(IntPtr, SaneParameters, long, CancellationToken)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, Spec=none cited, `674F90`, PENDING
  - Falsified if: Fails if _interop.Read returns bytesRead exceeding buffer.Length or if parameters.Lines * parameters.BytesPerLine overflows Int32 to a negative value passed to MemoryStream.
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.EnqueueAndDeliver(ScannerPageLease, CancellationToken)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, Spec=none cited, `91C6EC`, PENDING
  - Falsified if: Fails if delivery.Capacity <= 0 causes Dequeue on an empty queue under DropOldest, or if a lease is leaked when an exception occurs between Enqueue and DrainQueue.
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.DrainQueue(CancellationToken)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, Spec=none cited, `768910`, PENDING
  - Falsified if: Fails if RaisePageReady throws and callers do not clear remaining queued leases, or if concurrent DrainQueue calls race on s_CallbackOwner or out-of-order page delivery.
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.ClearQueue()` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, Spec=none cited, `E5A1FC`, PENDING
  - Falsified if: Fails if page.Dispose() throws mid-loop, leaving remaining leases in _queue undisposed and PublishStatisticsLocked uncalled.
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.StopCaptureTaskAsync(CancellationToken)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, Spec=none cited, `1F1F46`, PENDING
  - Falsified if: Fails if _handle is closed concurrently between the null check and _interop.Cancel(_handle), or if cancellationToken cancels WaitAsync leaving the background capture task still running while cts is disposed.
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.CloseNativeHandle()` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, Spec=none cited, `E4AA85`, PENDING
  - Falsified if: Fails if concurrent CloseNativeHandle calls double-call _interop.Exit() because _saneInitialized is not synchronized, or if _interop.Close(handle) runs while RunCaptureSession is still reading from handle.
- `Broiler.Input.Scanner.Linux.LinuxScannerProvider` in `src/Broiler.Input.Scanner.Linux/LinuxScannerProvider.cs` - Security=High, Spec=none cited, `FC5A28`, PENDING
  - Falsified if: Fails if concurrent RefreshDevicesAsync calls race on _knownDevices (which is not guarded by _gate) or if DiscoverDevices leaks SANE init/exit state across threads.
- `Broiler.Input.Scanner.Linux.LinuxScannerProvider.OpenAsync(InputDeviceDescriptor, ScannerOpenOptions, CancellationToken)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerProvider.cs` - Security=High, Spec=none cited, `4E3BFB`, PENDING
  - Falsified if: Fails if descriptor validation allows a non-available or mismatched device to be opened, or if ResolveBackendDeviceName returns a stale name after device reconnection.
- `Broiler.Input.Scanner.Linux.LinuxScannerProvider.DiscoverDevices()` in `src/Broiler.Input.Scanner.Linux/LinuxScannerProvider.cs` - Security=High, Spec=none cited, `C9AC0F`, PENDING
  - Falsified if: Fails if concurrent DiscoverDevices calls invoke _interop.Init/_interop.Exit without synchronization or if _interop.GetDevices throws/fails leaving _deviceNamesById stale.
- `Broiler.Input.Scanner.Linux.LinuxScannerProvider.ResolveBackendDeviceName(InputDeviceId)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerProvider.cs` - Security=High, Spec=none cited, `BF5B3A`, PENDING
  - Falsified if: Fails if concurrent DiscoverDevices calls clear _deviceNamesById between the fallback discovery and the second lock acquisition, causing a valid device ID lookup to return null.
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, Spec=none cited, `3CF175`, PENDING
  - Falsified if: _gate or _statisticsGate is bypassed when updating _activeTransfer/_activeCallback or COM objects and _worker resources leak on failure or disposal.
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.Dispose()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, Spec=none cited, `0CA968`, PENDING
  - Falsified if: _worker.Dispose() fails to interrupt and join the capture worker or leaves active COM transfer references unreleased.
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.DisposeAsync()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, Spec=none cited, `AE7ED7`, PENDING
  - Falsified if: _worker.DisposeAsync() completes before capture cancellation finishes or leaks active COM transfer references.
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.InterruptCapture()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, Spec=none cited, `3C9D75`, PENDING
  - Falsified if: Holding _gate across transfer.Cancel() deadlocks with RunCapture or transfer.Cancel() fails due to incompatible COM apartment state.
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.RunCapture()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, Spec=none cited, `756799`, PENDING
  - Falsified if: An exception during capture leaves _activeTransfer/_activeCallback populated or fails to release scanItem, rootItemObject, or devMgrObject in finally.
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.SelectScanItem(IWiaItem2, ScannerSourceKind, out ScannerSourceKind)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=Critical, Spec=none cited, `6F9F89`, PENDING
  - Falsified if: enumItems.Next returns a non-zero itemPointer for which WindowsComInterop.Wrap<IWiaItem2> returns null without releasing it, or fallbackItem/enumItems leaks on exit.
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.NegotiateFormat(IWiaItem2, IWiaItem2, ScannerSourceKind)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, Spec=none cited, `7A4391`, PENDING
  - Falsified if: Unchecked casts or ignored TryWriteInt32/TryWriteGuid failures leave mismatched WIA pixel format, DPI, or crop extents relative to the returned ScannerFormat.
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.OnStreamCompleted(IStream, ScannerFormat)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, Spec=none cited, `2B7BE6`, PENDING
  - Falsified if: Concurrent stream completion races _pageNumber/_capturedCount updates or misses RequestCancel() at MaxPages, causing extra pages or wrong duplex/batch flags.
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.ReadAllBytes(IStream)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=Critical, Spec=none cited, `55DAB5`, PENDING
  - Falsified if: length exceeds int.MaxValue or stream.Read returns early/errors leaving uninitialized trailing bytes in buffer passed to the caller.
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.PublishStatistics()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, Spec=none cited, `96F7EC`, PENDING
  - Falsified if: _statisticsChanged is invoked outside _statisticsGate or throws while holding _statisticsGate, causing out-of-order stats or lock contention.
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.WiaTransferCallback` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=Critical, Spec=none cited, `68754E`, PENDING
  - Falsified if: COM callback invocation order or missing FlushPendingPage/Release leaves _currentStream leaked or accessed concurrently across threads.
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.WiaTransferCallback.GetNextStream(int, string, string, out IStream)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=Critical, Spec=none cited, `512C97`, PENDING
  - Falsified if: CreateStreamOnHGlobal fails or succeeds without releasing a prior _currentStream, leaking the COM IStream reference.
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.WiaTransferCallback.TransferCallback(int, ref WiaTransferParams)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=Critical, Spec=none cited, `499791`, PENDING
  - Falsified if: Unmanaged WiaTransferParams marshaling mismatch or unhandled exception across the COM callback boundary crashes the native WIA caller.
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.WiaTransferCallback.FlushPendingPage()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, Spec=none cited, `AB69B9`, PENDING
  - Falsified if: OnStreamCompleted throws without executing the finally block or _currentStream is released twice on concurrent FlushPendingPage calls.
- `Broiler.Input.Scanner.Windows.WindowsScannerDeviceEnumerator` in `src/Broiler.Input.Scanner.Windows/WindowsScannerDeviceEnumerator.cs` - Security=High, Spec=none cited, `A50154`, PENDING
  - Falsified if: WIA COM activation, device enumeration, or property storage wrappers leak COM references or leave the thread apartment uninitialized.
- `Broiler.Input.Scanner.Windows.WindowsScannerDeviceEnumerator.EnumerateScanners()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerDeviceEnumerator.cs` - Security=Critical, Spec=none cited, `7FE2A0`, PENDING
  - Falsified if: enumDevInfo.Next returns a non-zero storagePointer where WindowsComInterop.Wrap returns null without releasing it, or devMgr/enumDevInfo leaks on exception.
- `Broiler.Input.Scanner.Windows.WindowsScannerDeviceEnumerator.ActivateDevice(InputDeviceDescriptor, out object?, out object?)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerDeviceEnumerator.cs` - Security=High, Spec=none cited, `73ABF9`, PENDING
  - Falsified if: CreateDevice fails after devMgr creation or succeeds before throwing without releasing devMgrObject and rootItemObject.
- `Broiler.Input.Scanner.Windows.WindowsScannerDeviceEnumerator.TryCreateDeviceManager()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerDeviceEnumerator.cs` - Security=Critical, Spec=none cited, `DD7B67`, PENDING
  - Falsified if: CoCreateInstance returns a non-zero pointer that fails Wrap<IWiaDevMgr2> or ThrowIfFailed throws while holding an un-released COM pointer.
- `Broiler.Input.Scanner.Windows.WindowsScannerDeviceEnumerator.CreateDeviceManager()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerDeviceEnumerator.cs` - Security=Critical, Spec=none cited, `E8C582`, PENDING
  - Falsified if: CoCreateInstance succeeds with a non-zero pointer but WindowsComInterop.Wrap<IWiaDevMgr2> returns null, leaking the raw COM reference.
- `Broiler.Input.Scanner.Windows.WindowsScannerDeviceEnumerator.FindMatchingWiaDeviceId(IWiaDevMgr2, InputDeviceId)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerDeviceEnumerator.cs` - Security=Critical, Spec=none cited, `D990C9`, PENDING
  - Falsified if: enumDevInfo.Next yields a non-zero storagePointer where Wrap returns null without Release, or enumDevInfo is non-null on failure and leaks.
- `Broiler.Input.Scanner.Windows.WindowsScannerImageParser` in `src/Broiler.Input.Scanner.Windows/WindowsScannerImageParser.cs` - Security=High, Spec=none cited, `35F259`, PENDING
  - Falsified if: DIB/BMP header offsets, stride calculations, or pixel buffer slices overflow or read past the input ReadOnlySpan<byte> bounds.
- `Broiler.Input.Scanner.Windows.WindowsScannerImageParser.ParseDibOrBmp(ReadOnlySpan<byte>)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerImageParser.cs` - Security=High, Spec=none cited, `7D6FDA`, PENDING
  - Falsified if: Checked arithmetic on colorsUsed/width*bitsPerPixel/pixelDataOffset overflows or sourceStride/destinationStride mismatch causes out-of-bounds span slicing.
- `Broiler.Input.Scanner.Windows.WindowsScannerInputDevice` in `src/Broiler.Input.Scanner.Windows/WindowsScannerInputDevice.cs` - Security=High, Spec=none cited, `43AD4B`, PENDING
  - Falsified if: If _captureSession is not disposed on both DisposeAsync and Dispose(true) or if StartAsync/CloseAsync leaves the capture session running after failure or disposal.
- `Broiler.Input.Scanner.Windows.WindowsScannerInputDevice.DisposeAsync()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerInputDevice.cs` - Security=High, Spec=none cited, `DB4BB9`, PENDING
  - Falsified if: If _captureSession.DisposeAsync() is skipped or base.Dispose(true) is omitted, leaving capture worker threads or WIA COM resources unreleased.
- `Broiler.Input.Scanner.Windows.WindowsScannerInputDevice.Dispose(bool)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerInputDevice.cs` - Security=High, Spec=none cited, `E6EAFC`, PENDING
  - Falsified if: If disposing is true and _captureSession.Dispose() is not invoked before base.Dispose(disposing), leaking capture session resources.
- `Broiler.Input.Scanner.Windows.WindowsScannerProvider` in `src/Broiler.Input.Scanner.Windows/WindowsScannerProvider.cs` - Security=High, Spec=none cited, `E06FF2`, PENDING
  - Falsified if: If GetDevicesAsync/RefreshDevicesAsync accesses _knownDevices concurrently without synchronization or fails to handle OS scanner enumeration failures.
- `Broiler.Input.Scanner.Windows.WindowsScannerProvider.GetDevicesAsync(CancellationToken)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerProvider.cs` - Security=High, Spec=none cited, `D6E7EF`, PENDING
  - Falsified if: If cancellation is not checked before enumeration or EnumerateScanners() leaks WIA COM device enumerator or property storage interfaces.
- `Broiler.Input.Scanner.Windows.WindowsScannerProvider.RefreshDevicesAsync(CancellationToken)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerProvider.cs` - Security=High, Spec=none cited, `D08E9B`, PENDING
  - Falsified if: If concurrent RefreshDevicesAsync calls race on _knownDevices across the GetDevicesAsync await or duplicate device IDs cause ToDictionary to throw.
- `Broiler.Input.Scanner.Windows.WindowsScannerProvider.OpenAsync(InputDeviceDescriptor, ScannerOpenOptions, CancellationToken)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerProvider.cs` - Security=High, Spec=none cited, `4B245C`, PENDING
  - Falsified if: If OpenAsync accepts non-scanner or unavailable descriptors or creates a device without checking options and cancellation.
- `Broiler.Input.Scanner.Windows.WiaPropSpec` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `A6B176`, PENDING
  - Falsified if: Sequential layout or IntPtr Value sizing mismatches the native Windows PROPSPEC struct passed by pointer to IWiaPropertyStorage.
- `Broiler.Input.Scanner.Windows.WiaTransferParams` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `838791`, PENDING
  - Falsified if: Sequential layout or field types/sizes mismatch the native Windows WIA_TRANSFER_PARAMS struct passed by reference across COM.
- `Broiler.Input.Scanner.Windows.IWiaDevMgr2` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `E84EC4`, PENDING
  - Falsified if: COM IID or method vtable declarations diverge from the native IWiaDevMgr2 interface definition in wia_lh.h.
- `Broiler.Input.Scanner.Windows.IWiaDevMgr2.EnumDeviceInfo(int, out IEnumWIA_DEV_INFO)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `4CDAE7`, PENDING
  - Falsified if: Vtable slot, PreserveSig, or parameter marshaling mismatches native IWiaDevMgr2::EnumDeviceInfo, or returned IEnumWIA_DEV_INFO is leaked.
- `Broiler.Input.Scanner.Windows.IWiaDevMgr2.CreateDevice(int, string, out IWiaItem2)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `25B59C`, PENDING
  - Falsified if: BSTR deviceId marshaling, vtable slot, or out IWiaItem2 COM ownership mismatches native IWiaDevMgr2::CreateDevice.
- `Broiler.Input.Scanner.Windows.IEnumWIA_DEV_INFO` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `8B8545`, PENDING
  - Falsified if: COM IID or vtable method ordering diverges from native IEnumWIA_DEV_INFO in wia_lh.h.
- `Broiler.Input.Scanner.Windows.IEnumWIA_DEV_INFO.Next(uint, out IntPtr, out uint)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `0BA763`, PENDING
  - Falsified if: Count exceeds 1 with single out IntPtr buffer causing native write overflow, or caller fails to release returned COM pointers.
- `Broiler.Input.Scanner.Windows.IEnumWIA_DEV_INFO.Skip(uint)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `7524B9`, PENDING
  - Falsified if: Vtable slot or PreserveSig calling convention mismatches native IEnumWIA_DEV_INFO::Skip.
- `Broiler.Input.Scanner.Windows.IEnumWIA_DEV_INFO.Reset()` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `C17181`, PENDING
  - Falsified if: Vtable slot or PreserveSig calling convention mismatches native IEnumWIA_DEV_INFO::Reset.
- `Broiler.Input.Scanner.Windows.IEnumWIA_DEV_INFO.Clone(out IEnumWIA_DEV_INFO)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `687FC7`, PENDING
  - Falsified if: Vtable slot or COM out parameter marshaling mismatches native IEnumWIA_DEV_INFO::Clone.
- `Broiler.Input.Scanner.Windows.IEnumWIA_DEV_INFO.GetCount(out uint)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `9DEF9C`, PENDING
  - Falsified if: Vtable slot or out uint parameter marshaling mismatches native IEnumWIA_DEV_INFO::GetCount.
- `Broiler.Input.Scanner.Windows.IWiaPropertyStorage` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `3282C7`, PENDING
  - Falsified if: COM IID or vtable method ordering diverges from native IWiaPropertyStorage in wia_lh.h.
- `Broiler.Input.Scanner.Windows.IWiaPropertyStorage.ReadMultiple(uint, IntPtr, IntPtr)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `83E799`, PENDING
  - Falsified if: Raw specs/values IntPtr buffers are undersized for count or vtable signature mismatches native IWiaPropertyStorage::ReadMultiple.
- `Broiler.Input.Scanner.Windows.IWiaPropertyStorage.WriteMultiple(uint, IntPtr, IntPtr, uint)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `7491FB`, PENDING
  - Falsified if: Raw specs/values IntPtr buffers are undersized for count or vtable signature mismatches native IWiaPropertyStorage::WriteMultiple.
- `Broiler.Input.Scanner.Windows.IWiaItem2` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `4641AB`, PENDING
  - Falsified if: COM IID or vtable slot ordering diverges from native IWiaItem2 (notably missing GetRootItem/EnumRegisterEventInfo/PostEvent before GetItemType).
- `Broiler.Input.Scanner.Windows.IWiaItem2.CreateChildItem(int, int, string, out IWiaItem2)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `3F7F7E`, PENDING
  - Falsified if: Vtable slot, BSTR marshaling, or out IWiaItem2 ownership mismatches native IWiaItem2::CreateChildItem.
- `Broiler.Input.Scanner.Windows.IWiaItem2.DeleteItem(int)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `D07BC3`, PENDING
  - Falsified if: Vtable slot or PreserveSig signature mismatches native IWiaItem2::DeleteItem.
- `Broiler.Input.Scanner.Windows.IWiaItem2.EnumChildItems(IntPtr, out IEnumWiaItem2)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `824F35`, PENDING
  - Falsified if: categoryGuid IntPtr is invalid when non-zero or vtable signature/ownership mismatches native IWiaItem2::EnumChildItems.
- `Broiler.Input.Scanner.Windows.IWiaItem2.FindItemByName(int, string, out IWiaItem2)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `AFA0B1`, PENDING
  - Falsified if: Vtable slot, BSTR marshaling, or out IWiaItem2 ownership mismatches native IWiaItem2::FindItemByName.
- `Broiler.Input.Scanner.Windows.IWiaItem2.GetItemCategory(out Guid)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `47BA62`, PENDING
  - Falsified if: Vtable slot or out Guid marshaling mismatches native IWiaItem2::GetItemCategory.
- `Broiler.Input.Scanner.Windows.IWiaItem2.GetItemType(out int)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `9068E8`, PENDING
  - Falsified if: Vtable slot index mismatches native IWiaItem2::GetItemType because preceding native slots GetRootItem/EnumRegisterEventInfo/PostEvent are omitted.
- `Broiler.Input.Scanner.Windows.IEnumWiaItem2` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `1F4C45`, PENDING
  - Falsified if: COM IID or vtable method ordering diverges from native IEnumWiaItem2 in wia_lh.h.
- `Broiler.Input.Scanner.Windows.IEnumWiaItem2.Next(uint, out IntPtr, out uint)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `2F61EC`, PENDING
  - Falsified if: Count exceeds 1 with single out IntPtr buffer causing native write overflow, or caller fails to release returned COM pointers.
- `Broiler.Input.Scanner.Windows.IEnumWiaItem2.Skip(uint)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `7524B9`, PENDING
  - Falsified if: Vtable slot or PreserveSig calling convention mismatches native IEnumWiaItem2::Skip.
- `Broiler.Input.Scanner.Windows.IEnumWiaItem2.Reset()` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `C17181`, PENDING
  - Falsified if: Vtable slot or PreserveSig calling convention mismatches native IEnumWiaItem2::Reset.
- `Broiler.Input.Scanner.Windows.IEnumWiaItem2.Clone(out IEnumWiaItem2)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `55BC7F`, PENDING
  - Falsified if: Vtable slot or COM out parameter marshaling mismatches native IEnumWiaItem2::Clone.
- `Broiler.Input.Scanner.Windows.IEnumWiaItem2.GetCount(out uint)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `9DEF9C`, PENDING
  - Falsified if: Vtable slot or out uint parameter marshaling mismatches native IEnumWiaItem2::GetCount.
- `Broiler.Input.Scanner.Windows.IWiaTransfer` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `B4487D`, PENDING
  - Falsified if: COM IID or vtable method ordering diverges from native IWiaTransfer in wia_lh.h.
- `Broiler.Input.Scanner.Windows.IWiaTransfer.Download(int, IWiaTransferCallback)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `6EE19C`, PENDING
  - Falsified if: Vtable slot or IWiaTransferCallback COM marshaling mismatches native IWiaTransfer::Download.
- `Broiler.Input.Scanner.Windows.IWiaTransfer.Upload(int, IStream, IWiaTransferCallback)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `F5E17C`, PENDING
  - Falsified if: Vtable slot, IStream, or IWiaTransferCallback COM marshaling mismatches native IWiaTransfer::Upload.
- `Broiler.Input.Scanner.Windows.IWiaTransfer.Cancel()` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `27B666`, PENDING
  - Falsified if: Vtable slot or PreserveSig signature mismatches native IWiaTransfer::Cancel.
- `Broiler.Input.Scanner.Windows.IWiaTransferCallback` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `7CC1FD`, PENDING
  - Falsified if: COM IID or vtable method ordering diverges from native IWiaTransferCallback in wia_lh.h.
- `Broiler.Input.Scanner.Windows.IWiaTransferCallback.TransferCallback(int, ref WiaTransferParams)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `EC25C3`, PENDING
  - Falsified if: By-ref WiaTransferParams layout or vtable slot mismatches native IWiaTransferCallback::TransferCallback.
- `Broiler.Input.Scanner.Windows.IWiaTransferCallback.GetNextStream(int, string, string, out IStream)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `9973BF`, PENDING
  - Falsified if: BSTR string marshaling or out IStream COM ownership mismatches native IWiaTransferCallback::GetNextStream.
- `Broiler.Input.Scanner.Windows.WindowsWiaPropertyHelper` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `291139`, PENDING
  - Falsified if: Any helper passes a misaligned stack pointer/VARTYPE to IWiaPropertyStorage or leaks native PropVariant allocations on return or exception.
- `Broiler.Input.Scanner.Windows.WindowsWiaPropertyHelper.TryReadString(IWiaPropertyStorage, uint)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `164151`, PENDING
  - Falsified if: PropVariantClear is skipped when ValueType is non-zero, or PointerValue is dereferenced as BSTR/LPWSTR when invalid.
- `Broiler.Input.Scanner.Windows.WindowsWiaPropertyHelper.TryReadInt32(IWiaPropertyStorage, uint, out int)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `C6B1D4`, PENDING
  - Falsified if: PropVariantClear is skipped when ValueType is non-zero, or ReadMultiple writes a non-32-bit value or wrong VARTYPE.
- `Broiler.Input.Scanner.Windows.WindowsWiaPropertyHelper.TryWriteInt32(IWiaPropertyStorage, uint, int)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `E797A6`, PENDING
  - Falsified if: PropVariant PointerValue union offset differs from native lVal or WriteMultiple accesses out-of-bounds beyond the stack PropVariant.
- `Broiler.Input.Scanner.Windows.WindowsWiaPropertyHelper.TryWriteGuid(IWiaPropertyStorage, uint, Guid)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, Spec=none cited, `F2789B`, PENDING
  - Falsified if: PropVariant VT_CLSID puuid offset differs from PointerValue or WriteMultiple retains the stack pointer to guidValue after returning.
- `Broiler.Input.Scanner.ScannerInputDevice` in `src/Broiler.Input.Scanner/ScannerInputDevice.cs` - Security=High, Spec=none cited, `35536D`, PENDING
  - Falsified if: CaptureStatistics reads or writes _captureStatistics outside _statisticsGate, or TransitionCaptureTo mutates _captureState and LastFaultCode concurrently without synchronization causing torn state or duplicate transitions.
- `Broiler.Input.Scanner.ScannerInputDevice.CaptureStatistics` in `src/Broiler.Input.Scanner/ScannerInputDevice.cs` - Security=High, Spec=none cited, `C2FFAF`, PENDING
  - Falsified if: CaptureStatistics reads _captureStatistics without holding _statisticsGate, allowing torn reads of the multi-field struct.
- `Broiler.Input.Scanner.ScannerInputDevice.SetCaptureStatistics(ScannerCaptureStatistics)` in `src/Broiler.Input.Scanner/ScannerInputDevice.cs` - Security=High, Spec=none cited, `31BC87`, PENDING
  - Falsified if: SetCaptureStatistics writes _captureStatistics without holding _statisticsGate, causing a data race or torn struct write with concurrent CaptureStatistics reads.
- `Broiler.Input.Scanner.ScannerPageLease` in `src/Broiler.Input.Scanner/ScannerPageLease.cs` - Security=High, Spec=none cited, `BA317E`, PENDING
  - Falsified if: Memory returns a ReadOnlyMemory<byte> backed by _buffer after Dispose() sets _buffer to null, or Dispose() fails to prevent post-disposal buffer access.
- `Broiler.Input.Scanner.ScannerPageLease.Memory` in `src/Broiler.Input.Scanner/ScannerPageLease.cs` - Security=High, Spec=none cited, `73FC8A`, PENDING
  - Falsified if: Memory returns a slice over a null _buffer instead of throwing ObjectDisposedException after Dispose(), or exposes a writable array reference.
- `Broiler.Input.Scanner.ScannerPageLease.Dispose()` in `src/Broiler.Input.Scanner/ScannerPageLease.cs` - Security=High, Spec=none cited, `94DA5E`, PENDING
  - Falsified if: Dispose() retains the reference to _buffer or throws when invoked multiple times.
- `Broiler.Input.Scanner.ScannerPreviewAdapter` in `src/Broiler.Input.Scanner/ScannerPreviewAdapter.cs` - Security=High, Spec=none cited, `F2F8BC`, PENDING
  - Falsified if: TryAcquireLatest, OnPageReady, or Dispose accesses _latestPage or _disposed outside _gate, leaking an undisposed ScannerPageLease or leaving PageReady subscribed after Dispose().
- `Broiler.Input.Scanner.ScannerPreviewAdapter.TryAcquireLatest(out ScannerPageLease?)` in `src/Broiler.Input.Scanner/ScannerPreviewAdapter.cs` - Security=High, Spec=none cited, `8FF0C2`, PENDING
  - Falsified if: TryAcquireLatest reads or clears _latestPage without holding _gate, allowing two callers to acquire the same lease or racing with OnPageReady disposal.
- `Broiler.Input.Scanner.ScannerPreviewAdapter.Dispose()` in `src/Broiler.Input.Scanner/ScannerPreviewAdapter.cs` - Security=High, Spec=none cited, `E2D9B8`, PENDING
  - Falsified if: Dispose() fails to unsubscribe OnPageReady under _gate or fails to dispose a pending _latestPage, leaking the lease or allowing post-disposal retention.
- `Broiler.Input.Scanner.ScannerPreviewAdapter.OnPageReady(ScannerPageReadyEvent)` in `src/Broiler.Input.Scanner/ScannerPreviewAdapter.cs` - Security=High, Spec=none cited, `662928`, PENDING
  - Falsified if: OnPageReady retains inputEvent.Page when _disposed is true or overwrites _latestPage without disposing the superseded ScannerPageLease under _gate.
- `Broiler.Input.Windows.WindowsCaptureWorker<T>` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, Spec=none cited, `AFA412`, PENDING
  - Falsified if: Thread synchronization via _gate, lifecycle TaskCompletionSources, or shutdown/disposal waiting deadlocks, leaks queued IDisposable items, or races between capture and delivery threads.
- `Broiler.Input.Windows.WindowsCaptureWorker.IsStopRequested` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, Spec=none cited, `B0CBFB`, PENDING
  - Falsified if: Reading _stopRequested without acquiring _gate or deadlocking on _gate returns stale stop state.
- `Broiler.Input.Windows.WindowsCaptureWorker.Metrics` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, Spec=none cited, `60A7FC`, PENDING
  - Falsified if: Snapshot of queue counters and _queue.Count is taken without _gate or reads inconsistent values across threads.
- `Broiler.Input.Windows.WindowsCaptureWorker.StartAsync(CancellationToken)` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, Spec=none cited, `D58821`, PENDING
  - Falsified if: Starting threads under _gate leaves threads or session state inconsistent if StartAsync throws, cancels, or races with StopAsync/Dispose.
- `Broiler.Input.Windows.WindowsCaptureWorker.EnableDelivery()` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, Spec=none cited, `FD97FD`, PENDING
  - Falsified if: Enabling delivery without holding _gate or omitting Monitor.PulseAll leaves the delivery thread blocked indefinitely.
- `Broiler.Input.Windows.WindowsCaptureWorker.TryEnqueue(T)` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, Spec=none cited, `D7BD44`, PENDING
  - Falsified if: Dropped, rejected, or post-stop items are not disposed under _gate or queue overflow/pulse logic loses items or leaks disposed/undisposed state.
- `Broiler.Input.Windows.WindowsCaptureWorker.StopAsync(CancellationToken)` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, Spec=none cited, `AB4DA4`, PENDING
  - Falsified if: Calling StopAsync from _deliveryThread deadlocks on _deliveryEnded or _stopRequested/interrupt fails to unblock capture and delivery threads.
- `Broiler.Input.Windows.WindowsCaptureWorker.Dispose()` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, Spec=none cited, `EF07A3`, PENDING
  - Falsified if: Dispose deadlocks while synchronously waiting for StopAsync or fails to mark _disposed under _gate before shutting down threads.
- `Broiler.Input.Windows.WindowsCaptureWorker.DisposeAsync()` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, Spec=none cited, `1E4225`, PENDING
  - Falsified if: DisposeAsync fails to set _disposed under _gate before delegating to StopAsync or leaves worker threads running.
- `Broiler.Input.Windows.WindowsCaptureWorker.RunCapture()` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, Spec=none cited, `E9DDFE`, PENDING
  - Falsified if: RunCapture exits without setting _captureEnded and pulsing _gate under _gate, or fails to clear queued items on failure.
- `Broiler.Input.Windows.WindowsCaptureWorker.RunDelivery()` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, Spec=none cited, `D1E5A6`, PENDING
  - Falsified if: Monitor.Wait loop misses wakeup conditions, leaks dequeued items when deliver throws, or exits without setting _deliveryEnded.
- `Broiler.Input.Windows.WindowsCaptureWorker.ClearQueue()` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, Spec=none cited, `02F47A`, PENDING
  - Falsified if: ClearQueue is invoked without holding _gate or leaves IDisposable items in _queue undisposed.
- `Broiler.Input.Windows.WindowsComApartmentScope` in `src/Broiler.Input.Windows/WindowsComApartmentScope.cs` - Security=High, Spec=none cited, `4067EF`, PENDING
  - Falsified if: CoUninitialize is skipped, called more than once, or called when CoInitializeEx returned RPC_E_CHANGED_MODE or failed.
- `Broiler.Input.Windows.WindowsComApartmentScope.Enter(Func<int, Exception>)` in `src/Broiler.Input.Windows/WindowsComApartmentScope.cs` - Security=High, Spec=none cited, `4036EB`, PENDING
  - Falsified if: CoInitializeEx HRESULT handling treats RPC_E_CHANGED_MODE as owning uninitialization or fails to throw on other failure HRESULTs.
- `Broiler.Input.Windows.WindowsComApartmentScope.EnterBestEffort()` in `src/Broiler.Input.Windows/WindowsComApartmentScope.cs` - Security=High, Spec=none cited, `3CDE17`, PENDING
  - Falsified if: _shouldUninitialize is true when CoInitializeEx fails or returns RPC_E_CHANGED_MODE, causing an unbalanced CoUninitialize.
- `Broiler.Input.Windows.WindowsComApartmentScope.Dispose()` in `src/Broiler.Input.Windows/WindowsComApartmentScope.cs` - Security=High, Spec=none cited, `108EE7`, PENDING
  - Falsified if: Dispose calls CoUninitialize multiple times or invokes it when _shouldUninitialize is false.
- `Broiler.Input.Windows.WindowsComInterop` in `src/Broiler.Input.Windows/WindowsComInterop.cs` - Security=Critical, Spec=none cited, `B11252`, PENDING
  - Falsified if: Raw COM pointer wrapping leaks an IUnknown reference on cast failure/exception or releases a pointer not owned by the caller.
- `Broiler.Input.Windows.WindowsComInterop.Wrap<TInterface>(IntPtr)` in `src/Broiler.Input.Windows/WindowsComInterop.cs` - Security=Critical, Spec=none cited, `3C5134`, PENDING
  - Falsified if: ReleaseIUnknown(pointer) is skipped on non-null pointer or called when GetOrCreateComObject does not AddRef, causing leaks or use-after-free.
- `Broiler.Input.Windows.WindowsComInterop.Release(object?)` in `src/Broiler.Input.Windows/WindowsComInterop.cs` - Security=High, Spec=none cited, `3C0046`, PENDING
  - Falsified if: Release passes null or an invalid/non-COM object to ComNative.ReleaseComObject when not guarded or mishandles early COM release semantics.
- `Broiler.Input.Windows.WindowsInputClock` in `src/Broiler.Input.Windows/WindowsInputClock.cs` - Security=High, Spec=none cited, `FC8CCC`, PENDING
  - Falsified if: QueryPerformanceFrequency fallback or QueryPerformanceCounter failure produces invalid ticks or zero/negative frequency.
- `Broiler.Input.Windows.WindowsInputClock.WindowsInputClock()` in `src/Broiler.Input.Windows/WindowsInputClock.cs` - Security=High, Spec=none cited, `DF2F10`, PENDING
  - Falsified if: _frequency can be zero or negative when QueryPerformanceFrequency returns true with a non-positive value or fails.
- `Broiler.Input.Windows.WindowsInputClock.GetTimestamp()` in `src/Broiler.Input.Windows/WindowsInputClock.cs` - Security=High, Spec=none cited, `C740D4`, PENDING
  - Falsified if: GetTimestamp pairs QPC ticks with Stopwatch.Frequency or fails to fall back to Stopwatch.GetTimestamp when QueryPerformanceCounter returns false.
- `Broiler.Input.Windows.WindowsInputMessageDispatcher` in `src/Broiler.Input.Windows/WindowsInputMessageDispatcher.cs` - Security=High, Spec=none cited, `84E662`, PENDING
  - Falsified if: Concurrent Dispose() and AddSink() race on unsynchronized _disposed field allowing sinks to be added after disposal or double unsubscription.
- `Broiler.Input.Windows.WindowsInputMessageDispatcher.AddSink(IWindowsInputMessageSink)` in `src/Broiler.Input.Windows/WindowsInputMessageDispatcher.cs` - Security=High, Spec=none cited, `EBDDD3`, PENDING
  - Falsified if: ThrowIfDisposed() executes outside lock (_gate), allowing a sink to be added after Dispose() clears _sinks.
- `Broiler.Input.Windows.WindowsInputMessageDispatcher.Dispose()` in `src/Broiler.Input.Windows/WindowsInputMessageDispatcher.cs` - Security=High, Spec=none cited, `AD041E`, PENDING
  - Falsified if: Unsynchronized _disposed check-then-set outside lock (_gate) allows concurrent Dispose() calls to race on host unsubscription and sink cleanup.
- `Broiler.Input.Windows.WindowsInputMessageDispatcher.OnMessageReceived(WindowsInputMessage)` in `src/Broiler.Input.Windows/WindowsInputMessageDispatcher.cs` - Security=High, Spec=none cited, `6B18A4`, PENDING
  - Falsified if: Locking _gate only for array snapshot allows a concurrently removed or disposed sink in the snapshot to still receive ProcessMessage calls.
- `Broiler.Input.Windows.WindowsInputMessageDispatcher.RemoveSink(IWindowsInputMessageSink)` in `src/Broiler.Input.Windows/WindowsInputMessageDispatcher.cs` - Security=High, Spec=none cited, `5CB3BA`, PENDING
  - Falsified if: Lock (_gate) fails to synchronize _sinks removal against concurrent AddSink, OnMessageReceived, or Dispose calls.
- `Broiler.Input.Windows.WindowsInputMessageSubscription` in `src/Broiler.Input.Windows/WindowsInputMessageSubscription.cs` - Security=High, Spec=none cited, `1E7A86`, PENDING
  - Falsified if: Interlocked.Exchange on _disposed fails to ensure _dispose executes at most once across concurrent Dispose() calls.
- `Broiler.Input.Windows.WindowsInputMessageSubscription.Dispose()` in `src/Broiler.Input.Windows/WindowsInputMessageSubscription.cs` - Security=High, Spec=none cited, `731B13`, PENDING
  - Falsified if: Non-atomic _disposed transition allows _dispose() to be invoked multiple times under concurrent Dispose() calls.
- `Broiler.Input.Windows.WindowsRawInputReader` in `src/Broiler.Input.Windows/WindowsRawInputReader.cs` - Security=Critical, Spec=none cited, `103979`, PENDING
  - Falsified if: GetRawInputData returns fewer bytes than RawInputHeader plus RawMouse or RawKeyboard before Marshal.PtrToStructure reads from the pinned buffer, or GCHandle.Free is skipped
- `Broiler.Input.Windows.WindowsRawInputReader.TryRead(IntPtr, out WindowsRawInputReport)` in `src/Broiler.Input.Windows/WindowsRawInputReader.cs` - Security=Critical, Spec=none cited, `5BE356`, PENDING
  - Falsified if: Marshal.PtrToStructure reads RawMouse or RawKeyboard from pinned buffer without verifying size >= Marshal.SizeOf<RawInputHeader>() + payload struct size, risking out-of-bounds unmanaged read.
- `Broiler.Input.Windows.WindowsRawInputRegistrationCoordinator` in `src/Broiler.Input.Windows/WindowsRawInputRegistrationCoordinator.cs` - Security=High, Spec=none cited, `378958`, PENDING
  - Falsified if: Concurrent Register/Release races or RAWINPUTDEVICE struct marshaling mismatch desynchronize _leases from OS Raw Input registration state.
- `Broiler.Input.Windows.WindowsRawInputRegistrationCoordinator.Register(WindowsRawInputDeviceKind, ushort, ushort, IntPtr, WindowsRawInputRegistrationOptions?)` in `src/Broiler.Input.Windows/WindowsRawInputRegistrationCoordinator.cs` - Security=High, Spec=none cited, `2C1716`, PENDING
  - Falsified if: Lock (_gate) fails to prevent concurrent duplicate OS Raw Input registration or leaks native registration if lease creation fails after RegisterNative succeeds.
- `Broiler.Input.Windows.WindowsRawInputRegistrationCoordinator.Release(WindowsRawInputRegistrationLease)` in `src/Broiler.Input.Windows/WindowsRawInputRegistrationCoordinator.cs` - Security=High, Spec=none cited, `C60315`, PENDING
  - Falsified if: TryRegisterNative(RidevRemove) executes even when lease is no longer the active entry in _leases, or _leases removal races without lock (_gate).
- `Broiler.Input.Windows.WindowsRawInputRegistrationCoordinator.RegisterNative(ushort, ushort, uint, IntPtr, string)` in `src/Broiler.Input.Windows/WindowsRawInputRegistrationCoordinator.cs` - Security=High, Spec=none cited, `E08128`, PENDING
  - Falsified if: Win32 error code from TryRegisterNative is dropped or overwritten before constructing Win32Exception.
- `Broiler.Input.Windows.WindowsRawInputRegistrationCoordinator.TryRegisterNative(ushort, ushort, uint, IntPtr, out int)` in `src/Broiler.Input.Windows/WindowsRawInputRegistrationCoordinator.cs` - Security=Critical, Spec=none cited, `206E06`, PENDING
  - Falsified if: RawInputDevice layout or Marshal.SizeOf<RawInputDevice>() cbSize mismatches Win32 RAWINPUTDEVICE, or Marshal.GetLastWin32Error() is not captured immediately on RegisterRawInputDevices failure.
- `Broiler.Input.Windows.WindowsRawInputRegistrationLease` in `src/Broiler.Input.Windows/WindowsRawInputRegistrationLease.cs` - Security=High, Spec=none cited, `6B2A40`, PENDING
  - Falsified if: Dispose() allows _owner.Release(this) to run more than once concurrently or IsDisposed reads stale _disposed state across threads.
- `Broiler.Input.Windows.WindowsRawInputRegistrationLease.IsDisposed` in `src/Broiler.Input.Windows/WindowsRawInputRegistrationLease.cs` - Security=High, Spec=none cited, `B317AD`, PENDING
  - Falsified if: Reading _disposed without Volatile.Read returns stale disposal state across threads.
- `Broiler.Input.Windows.WindowsRawInputRegistrationLease.Dispose()` in `src/Broiler.Input.Windows/WindowsRawInputRegistrationLease.cs` - Security=High, Spec=none cited, `BF8F58`, PENDING
  - Falsified if: Non-atomic _disposed check-then-set allows _owner.Release(this) to execute multiple times under concurrent Dispose() calls.
- `Broiler.Input.InputDevice` in `src/Broiler.Input/InputDevice.cs` - Security=High, Spec=none cited, `F77F0A`, PENDING
  - Falsified if: State transitions, StateChanged dispatch, and _disposed checks are unsynchronized and race with concurrent Dispose(bool) or async lifecycle calls.
- `Broiler.Input.InputDevice.Dispose(bool)` in `src/Broiler.Input/InputDevice.cs` - Security=High, Spec=none cited, `6FBC25`, PENDING
  - Falsified if: Non-atomic _disposed check-then-set allows concurrent or re-entrant disposal, and TransitionTo executes before _disposed is set while ignoring the disposing flag.
- `Broiler.Input.InputDevice.NextEventHeader(InputTimestamp?)` in `src/Broiler.Input/InputDevice.cs` - Security=High, Spec=none cited, `A53E0F`, PENDING
  - Falsified if: Increments _sequenceNumber and issues headers without checking _disposed or device State, allowing events to be stamped after disposal.

## 10. What This Record Does Not Say

It is not an approval of the component, and a full table above would not be one either. It
records which declarations somebody stated a decision about, and against which version of
each. It does not record what they read, how long they spent, or whether they were right.

A fingerprint is six hex characters of SHA-256 over a declaration's token texts. It answers
whether a unit changed since a decision was recorded against it. It is not a collision-free
identifier across units and it is not a cryptographic commitment, so it detects a change and
does not resist a forger with commit access.

An assessment is a comment, so changing one moves no fingerprint anywhere, and nothing
mechanical checks that it is right; the check holds its values to their vocabularies and no
further.

972 of the 972 assessed units declare `Origin=AI`. Reading a declaration is the only thing
that makes it read.
