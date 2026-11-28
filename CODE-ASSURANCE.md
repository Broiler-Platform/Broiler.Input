# Broiler.Input Code Assurance

GENERATED - DO NOT EDIT MANUALLY. Regenerate with
`dotnet tool run hairs -- assurance generate --root .`, which rewrites this file,
`HUMAN_REVIEW.md`, `hairs.manifest.json` and every generated source header from the
product tree.

**No code unit in this component carries a decision on its human line yet.** This report
records that absence precisely. It is not a claim that the code is reviewed, assured or safe,
and the figures below are the measurement of how far from that claim the per-unit record is.

## Summary

| Metric | Value |
|---|---:|
| Files scanned | 235 |
| Files not covered | 0 |
| Files carrying an annotation | 188 |
| Code units | 2176 |
| Relevant | 972 |
| Exempt by predicate | 1204 |
| Annotated | 972 of 972 (100%) |
| Human reviewed | 0 of 972 (0%) |
| Unverified | 972 |

## Review states

| State | Count |
|---|---:|
| NEW | 0 |
| AI_ASSESSED | 0 |
| HUMAN_PENDING | 972 |
| HUMAN_APPROVED_PENDING_FINGERPRINT | 0 |
| VERIFIED | 0 |
| STALE | 0 |
| EXEMPT | 1204 |

## IP risk

| Value | Units |
|---|---:|
| None | 205 |
| Low | 767 |
| Medium | 0 |
| High | 0 |
| Unknown | 0 |
| *not annotated* | 0 |

## Security risk

| Value | Units |
|---|---:|
| None | 77 |
| Low | 338 |
| Medium | 253 |
| High | 221 |
| Critical | 83 |
| *not annotated* | 0 |

## Resource impact

| Metric | Value |
|---|---:|
| Maximum | 5 / 10 |
| Average over annotated units | 1.0 / 10 |
| Units scored | 972 |

## High-security review areas

- `Broiler.Input.Android.AndroidInputProvider<TDevice,TOptions>` in `src/Broiler.Input.Android/AndroidInputProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Android.AndroidInputProvider.RegisterDevice(InputDeviceDescriptor)` in `src/Broiler.Input.Android/AndroidInputProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Android.AndroidInputProvider.RemoveDevice(InputDeviceId)` in `src/Broiler.Input.Android/AndroidInputProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Android.AndroidInputProvider.NotifyCaptureLost(string)` in `src/Broiler.Input.Android/AndroidInputProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Android.AndroidInputProvider.GetDevicesAsync(CancellationToken)` in `src/Broiler.Input.Android/AndroidInputProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Android.AndroidInputProvider.OpenAsync(InputDeviceDescriptor, TOptions, CancellationToken)` in `src/Broiler.Input.Android/AndroidInputProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Android.AndroidInputProvider.TryGetOpenDevice(InputDeviceId, out TDevice?)` in `src/Broiler.Input.Android/AndroidInputProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Android.AndroidUptimeInputClock` in `src/Broiler.Input.Android/AndroidUptimeInputClock.cs` - Security=High, human line PENDING
- `Broiler.Input.Android.AndroidUptimeInputClock.Observe(long)` in `src/Broiler.Input.Android/AndroidUptimeInputClock.cs` - Security=High, human line PENDING
- `Broiler.Input.Android.AndroidUptimeInputClock.GetTimestamp()` in `src/Broiler.Input.Android/AndroidUptimeInputClock.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.Dispose()` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.DisposeAsync()` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.InterruptCapture()` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.RunCapture()` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.CreateSourceReaderAttributes()` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.NegotiateFormat(IMFSourceReader)` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.NegotiateDefaultFormat(IMFSourceReader)` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.SelectNativeMediaType(IMFSourceReader, int)` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.ReadOneFrame(IMFSourceReader, ref CameraFormat)` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.CaptureSample(IMFSample, CameraFormat, long, CameraFrameFlags)` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraCaptureSession.PublishStatistics()` in `src/Broiler.Input.Camera.Windows/WindowsCameraCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator.EnumerateVideoDevices()` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator.ActivateMediaSource(InputDeviceDescriptor, out object?, out object?)` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator.EnumerateActivates()` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator.TryActivateMediaSourceFromSymbolicLink(string, out IMFMediaSource?, out object?, out InputCameraException?)` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator.SetFrameServerShareMode(IMFAttributes)` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator.GetAllocatedString(IMFAttributes, Guid)` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator.ActivateEntry` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraDeviceEnumerator.ActivateEntry.Dispose()` in `src/Broiler.Input.Camera.Windows/WindowsCameraDeviceEnumerator.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraInputDevice` in `src/Broiler.Input.Camera.Windows/WindowsCameraInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraInputDevice.StartAsync(CancellationToken)` in `src/Broiler.Input.Camera.Windows/WindowsCameraInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraInputDevice.DisposeAsync()` in `src/Broiler.Input.Camera.Windows/WindowsCameraInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraInputDevice.Dispose(bool)` in `src/Broiler.Input.Camera.Windows/WindowsCameraInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraMediaType` in `src/Broiler.Input.Camera.Windows/WindowsCameraMediaType.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraMediaType.ReadFormat(IMFMediaType)` in `src/Broiler.Input.Camera.Windows/WindowsCameraMediaType.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraMediaType.TryGetPackedUInt32Pair(IMFAttributes, ref Guid, out uint, out uint)` in `src/Broiler.Input.Camera.Windows/WindowsCameraMediaType.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraProvider` in `src/Broiler.Input.Camera.Windows/WindowsCameraProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraProvider.GetDevicesAsync(CancellationToken)` in `src/Broiler.Input.Camera.Windows/WindowsCameraProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraProvider.RefreshDevicesAsync(CancellationToken)` in `src/Broiler.Input.Camera.Windows/WindowsCameraProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.WindowsCameraProvider.OpenAsync(InputDeviceDescriptor, CameraOpenOptions, CancellationToken)` in `src/Broiler.Input.Camera.Windows/WindowsCameraProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.MediaFoundationPlatformScope` in `src/Broiler.Input.Camera.Windows/WindowsMediaFoundationLifetime.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.MediaFoundationPlatformScope.MediaFoundationPlatformScope()` in `src/Broiler.Input.Camera.Windows/WindowsMediaFoundationLifetime.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.Windows.MediaFoundationPlatformScope.Dispose()` in `src/Broiler.Input.Camera.Windows/WindowsMediaFoundationLifetime.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.CameraFrameLease` in `src/Broiler.Input.Camera/CameraFrameLease.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.CameraFrameLease.Memory` in `src/Broiler.Input.Camera/CameraFrameLease.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.CameraFrameLease.Dispose()` in `src/Broiler.Input.Camera/CameraFrameLease.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.CameraInputDevice` in `src/Broiler.Input.Camera/CameraInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.CameraInputDevice.CaptureStatistics` in `src/Broiler.Input.Camera/CameraInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.CameraInputDevice.SetCaptureStatistics(CameraCaptureStatistics)` in `src/Broiler.Input.Camera/CameraInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.CameraLatestFramePreviewAdapter` in `src/Broiler.Input.Camera/CameraLatestFramePreviewAdapter.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.CameraLatestFramePreviewAdapter.TryAcquireLatest(out CameraFrameLease?)` in `src/Broiler.Input.Camera/CameraLatestFramePreviewAdapter.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.CameraLatestFramePreviewAdapter.Dispose()` in `src/Broiler.Input.Camera/CameraLatestFramePreviewAdapter.cs` - Security=High, human line PENDING
- `Broiler.Input.Camera.CameraLatestFramePreviewAdapter.OnFrameReady(CameraFrameReadyEvent)` in `src/Broiler.Input.Camera/CameraLatestFramePreviewAdapter.cs` - Security=High, human line PENDING
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardInputDevice` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardInputDevice.OpenAsync(CancellationToken)` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardInputDevice.StartAsync(CancellationToken)` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardInputDevice.CloseAsync(CancellationToken)` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardInputDevice.DisposeAsync()` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardInputDevice.Dispose(bool)` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardProvider` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardProvider.GetDevicesAsync(CancellationToken)` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardProvider.RefreshDevicesAsync(CancellationToken)` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Keyboard.Linux.LinuxKeyboardProvider.OpenAsync(InputDeviceDescriptor, KeyboardOpenOptions, CancellationToken)` in `src/Broiler.Input.Keyboard.Linux/LinuxKeyboardProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Keyboard.Windows.WindowsKeyboardInputDevice` in `src/Broiler.Input.Keyboard.Windows/WindowsKeyboardInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Keyboard.Windows.WindowsKeyboardInputDevice.IsKeyDown(int)` in `src/Broiler.Input.Keyboard.Windows/WindowsKeyboardInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Keyboard.Windows.WindowsKeyboardProvider` in `src/Broiler.Input.Keyboard.Windows/WindowsKeyboardProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Keyboard.Windows.WindowsKeyboardProvider.OpenAsync(InputDeviceDescriptor, KeyboardOpenOptions, CancellationToken)` in `src/Broiler.Input.Keyboard.Windows/WindowsKeyboardProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Keyboard.Windows.WindowsKeyboardProvider.OpenDefaultAsync(KeyboardOpenOptions?, CancellationToken)` in `src/Broiler.Input.Keyboard.Windows/WindowsKeyboardProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Keyboard.Windows.WindowsKeyboardProvider.RegisterRawInput(IntPtr, WindowsRawInputRegistrationCoordinator, WindowsRawInputRegistrationOptions?)` in `src/Broiler.Input.Keyboard.Windows/WindowsKeyboardProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEvdevDeviceCache` in `src/Broiler.Input.Linux/LinuxEvdevDeviceCache.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEvdevDeviceCache.Discover()` in `src/Broiler.Input.Linux/LinuxEvdevDeviceCache.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEvdevDeviceCache.Resolve(InputDeviceId)` in `src/Broiler.Input.Linux/LinuxEvdevDeviceCache.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEvdevDeviceCache.Refresh(IInputClock, Action<InputDeviceChange>)` in `src/Broiler.Input.Linux/LinuxEvdevDeviceCache.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEvdevDeviceDiscovery` in `src/Broiler.Input.Linux/LinuxEvdevDeviceDiscovery.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEvdevDeviceDiscovery.Discover(LinuxEvdevDeviceKind, LinuxEvdevProviderOptions?)` in `src/Broiler.Input.Linux/LinuxEvdevDeviceDiscovery.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEvdevDeviceDiscovery.GetAvailability(string)` in `src/Broiler.Input.Linux/LinuxEvdevDeviceDiscovery.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEventDeviceAccessProbe` in `src/Broiler.Input.Linux/LinuxEventDeviceAccessProbe.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEventDeviceAccessProbe.GetEventDevicePaths(string)` in `src/Broiler.Input.Linux/LinuxEventDeviceAccessProbe.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEventDeviceAccessProbe.CheckEventDeviceAccess(string)` in `src/Broiler.Input.Linux/LinuxEventDeviceAccessProbe.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEventDeviceAccessProbe.CanOpenForRead(string)` in `src/Broiler.Input.Linux/LinuxEventDeviceAccessProbe.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEventDeviceReadLoop` in `src/Broiler.Input.Linux/LinuxEventDeviceReadLoop.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEventDeviceReadLoop.Run(Action<LinuxInputEvent>, Action<InputFault>, CancellationToken)` in `src/Broiler.Input.Linux/LinuxEventDeviceReadLoop.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEventDeviceReadLoop.PollOnce(CancellationToken, Action<InputFault>)` in `src/Broiler.Input.Linux/LinuxEventDeviceReadLoop.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEventDeviceReadLoop.ReadAvailable(byte[], byte[], ref int, Action<LinuxInputEvent>, Action<InputFault>, CancellationToken)` in `src/Broiler.Input.Linux/LinuxEventDeviceReadLoop.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEventDeviceReadLoop.DispatchParsedEvents(byte[], ref int, Action<LinuxInputEvent>, Action<InputFault>, CancellationToken)` in `src/Broiler.Input.Linux/LinuxEventDeviceReadLoop.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEventDeviceStream` in `src/Broiler.Input.Linux/LinuxEventDeviceStream.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEventDeviceStream.FileDescriptor` in `src/Broiler.Input.Linux/LinuxEventDeviceStream.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEventDeviceStream.TryGetAbsoluteAxis(ushort, out int, out int, out int)` in `src/Broiler.Input.Linux/LinuxEventDeviceStream.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEventDeviceStream.Open(string, string?)` in `src/Broiler.Input.Linux/LinuxEventDeviceStream.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxEventDeviceStream.Dispose()` in `src/Broiler.Input.Linux/LinuxEventDeviceStream.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxInputEventParser` in `src/Broiler.Input.Linux/LinuxInputEventParser.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxInputEventParser.TryRead64(ReadOnlySpan<byte>, out LinuxInputEvent, out int)` in `src/Broiler.Input.Linux/LinuxInputEventParser.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxInputEventParser.ReadAll64(ReadOnlySpan<byte>, ICollection<LinuxInputEvent>)` in `src/Broiler.Input.Linux/LinuxInputEventParser.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxReadLoopSession` in `src/Broiler.Input.Linux/LinuxReadLoopSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxReadLoopSession.Start(Action<CancellationToken>, CancellationToken)` in `src/Broiler.Input.Linux/LinuxReadLoopSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Linux.LinuxReadLoopSession.StopAsync()` in `src/Broiler.Input.Linux/LinuxReadLoopSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.Dispose()` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.DisposeAsync()` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.InterruptCapture()` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.RunCapture()` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.ActivateAudioClient(IMMDevice, out object?)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.GetMixFormat(IAudioClient, out IntPtr)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.ReadAvailablePackets(IAudioCaptureClient, MicrophoneFormat)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.CapturePacket(IntPtr, uint, AudioClientBufferFlags, ulong, ulong, MicrophoneFormat)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneCaptureSession.PublishStatistics()` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneEndpointEnumerator` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneEndpointEnumerator.EnumerateCaptureDevices()` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneEndpointEnumerator.TryGetDefaultCaptureDevice(MicrophoneEndpointRole)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneEndpointEnumerator.GetDevice(InputDeviceDescriptor, MicrophoneEndpointRole, out object?)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneEndpointEnumerator.CreateEnumerator(out object?)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneEndpointEnumerator.GetDefaultEndpointIds(IMMDeviceEnumerator)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneEndpointEnumerator.GetDeviceId(IMMDevice)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneEndpointEnumerator.GetFriendlyName(IMMDevice)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneEndpointEnumerator.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneInputDevice` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneInputDevice.DisposeAsync()` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneInputDevice.Dispose(bool)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneProvider` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneProvider.GetDevicesAsync(CancellationToken)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneProvider.RefreshDevicesAsync(CancellationToken)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.Windows.WindowsMicrophoneProvider.OpenAsync(InputDeviceDescriptor, MicrophoneOpenOptions, CancellationToken)` in `src/Broiler.Input.Microphone.Windows/WindowsMicrophoneProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.MicrophoneBufferLease` in `src/Broiler.Input.Microphone/MicrophoneBufferLease.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.MicrophoneBufferLease.Memory` in `src/Broiler.Input.Microphone/MicrophoneBufferLease.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.MicrophoneBufferLease.Dispose()` in `src/Broiler.Input.Microphone/MicrophoneBufferLease.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.MicrophoneInputDevice` in `src/Broiler.Input.Microphone/MicrophoneInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.MicrophoneInputDevice.CaptureStatistics` in `src/Broiler.Input.Microphone/MicrophoneInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Microphone.MicrophoneInputDevice.SetCaptureStatistics(MicrophoneCaptureStatistics)` in `src/Broiler.Input.Microphone/MicrophoneInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Mouse.Linux.LinuxMouseInputDevice` in `src/Broiler.Input.Mouse.Linux/LinuxMouseInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Mouse.Linux.LinuxMouseInputDevice.OpenAsync(CancellationToken)` in `src/Broiler.Input.Mouse.Linux/LinuxMouseInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Mouse.Linux.LinuxMouseInputDevice.StartAsync(CancellationToken)` in `src/Broiler.Input.Mouse.Linux/LinuxMouseInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Mouse.Linux.LinuxMouseInputDevice.CloseAsync(CancellationToken)` in `src/Broiler.Input.Mouse.Linux/LinuxMouseInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Mouse.Linux.LinuxMouseInputDevice.DisposeAsync()` in `src/Broiler.Input.Mouse.Linux/LinuxMouseInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Mouse.Linux.LinuxMouseInputDevice.Dispose(bool)` in `src/Broiler.Input.Mouse.Linux/LinuxMouseInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Mouse.Linux.LinuxMouseProvider` in `src/Broiler.Input.Mouse.Linux/LinuxMouseProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Mouse.Linux.LinuxMouseProvider.GetDevicesAsync(CancellationToken)` in `src/Broiler.Input.Mouse.Linux/LinuxMouseProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Mouse.Linux.LinuxMouseProvider.RefreshDevicesAsync(CancellationToken)` in `src/Broiler.Input.Mouse.Linux/LinuxMouseProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Mouse.Linux.LinuxMouseProvider.OpenAsync(InputDeviceDescriptor, MouseOpenOptions, CancellationToken)` in `src/Broiler.Input.Mouse.Linux/LinuxMouseProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Mouse.Windows.WindowsMouseInputDevice.WheelPositionFromLParam(in WindowsInputMessage, WindowsMouseMessageOptions)` in `src/Broiler.Input.Mouse.Windows/WindowsMouseInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Mouse.Windows.WindowsMouseProvider` in `src/Broiler.Input.Mouse.Windows/WindowsMouseProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Mouse.Windows.WindowsMouseProvider.OpenAsync(InputDeviceDescriptor, MouseOpenOptions, CancellationToken)` in `src/Broiler.Input.Mouse.Windows/WindowsMouseProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Mouse.Windows.WindowsMouseProvider.OpenDefaultAsync(MouseOpenOptions?, CancellationToken)` in `src/Broiler.Input.Mouse.Windows/WindowsMouseProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Mouse.Windows.WindowsMouseProvider.RegisterRawInput(IntPtr, WindowsRawInputRegistrationCoordinator, WindowsRawInputRegistrationOptions?)` in `src/Broiler.Input.Mouse.Windows/WindowsMouseProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Mouse.Windows.WindowsMouseProvider.BeginMouseLeaveTracking(IntPtr)` in `src/Broiler.Input.Mouse.Windows/WindowsMouseProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.StartAsync(CancellationToken)` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.StopAsync(CancellationToken)` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.CloseAsync(CancellationToken)` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.DeliverScannedPage(byte[], int, int, ScannerFormat?, IEnumerable<ScannerImagePlane>?, ScannerPageFlags, ScannerRotation, ScannerColorSpace, long)` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.ReportFault(ScannerFaultCode, string, InputErrorCategory)` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.IAndroidInputDevice.NotifyRemoved(InputFault)` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.IAndroidInputDevice.NotifyCaptureLost(string)` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.ClearQueueLocked()` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Android.AndroidScannerInputDevice.PublishStatisticsLocked()` in `src/Broiler.Input.Scanner.Android/AndroidScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.Init(out int)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.Exit()` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.GetDevices(bool, out IReadOnlyList<SaneDeviceInfo>)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.Open(string, out IntPtr)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.Close(IntPtr)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.TrySetStringOption(IntPtr, string, string)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.TrySetIntOrFixedOption(IntPtr, string, double)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.GetParameters(IntPtr, out SaneParameters)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.Start(IntPtr)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.Read(IntPtr, Span<byte>, out int)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.Cancel(IntPtr)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.NativeLinuxSaneInterop.TryFindOption(IntPtr, string, out int, out NativeSane.SaneOptionDescriptor)` in `src/Broiler.Input.Scanner.Linux/LinuxSaneInterop.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.OpenAsync(CancellationToken)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.StartAsync(CancellationToken)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.DisposeAsync()` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.Dispose(bool)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.RunCaptureSession(IntPtr, ScannerFormat, CancellationToken)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.ReadPageBytes(IntPtr, SaneParameters, long, CancellationToken)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.EnqueueAndDeliver(ScannerPageLease, CancellationToken)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.DrainQueue(CancellationToken)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.ClearQueue()` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.StopCaptureTaskAsync(CancellationToken)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.LinuxScannerInputDevice.CloseNativeHandle()` in `src/Broiler.Input.Scanner.Linux/LinuxScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.LinuxScannerProvider` in `src/Broiler.Input.Scanner.Linux/LinuxScannerProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.LinuxScannerProvider.OpenAsync(InputDeviceDescriptor, ScannerOpenOptions, CancellationToken)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.LinuxScannerProvider.DiscoverDevices()` in `src/Broiler.Input.Scanner.Linux/LinuxScannerProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Linux.LinuxScannerProvider.ResolveBackendDeviceName(InputDeviceId)` in `src/Broiler.Input.Scanner.Linux/LinuxScannerProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.Dispose()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.DisposeAsync()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.InterruptCapture()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.RunCapture()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.SelectScanItem(IWiaItem2, ScannerSourceKind, out ScannerSourceKind)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.NegotiateFormat(IWiaItem2, IWiaItem2, ScannerSourceKind)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.OnStreamCompleted(IStream, ScannerFormat)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.ReadAllBytes(IStream)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.PublishStatistics()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.WiaTransferCallback` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.WiaTransferCallback.GetNextStream(int, string, string, out IStream)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.WiaTransferCallback.TransferCallback(int, ref WiaTransferParams)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerCaptureSession.WiaTransferCallback.FlushPendingPage()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerCaptureSession.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerDeviceEnumerator` in `src/Broiler.Input.Scanner.Windows/WindowsScannerDeviceEnumerator.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerDeviceEnumerator.EnumerateScanners()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerDeviceEnumerator.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerDeviceEnumerator.ActivateDevice(InputDeviceDescriptor, out object?, out object?)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerDeviceEnumerator.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerDeviceEnumerator.TryCreateDeviceManager()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerDeviceEnumerator.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerDeviceEnumerator.CreateDeviceManager()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerDeviceEnumerator.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerDeviceEnumerator.FindMatchingWiaDeviceId(IWiaDevMgr2, InputDeviceId)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerDeviceEnumerator.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerImageParser` in `src/Broiler.Input.Scanner.Windows/WindowsScannerImageParser.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerImageParser.ParseDibOrBmp(ReadOnlySpan<byte>)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerImageParser.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerInputDevice` in `src/Broiler.Input.Scanner.Windows/WindowsScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerInputDevice.DisposeAsync()` in `src/Broiler.Input.Scanner.Windows/WindowsScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerInputDevice.Dispose(bool)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerProvider` in `src/Broiler.Input.Scanner.Windows/WindowsScannerProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerProvider.GetDevicesAsync(CancellationToken)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerProvider.RefreshDevicesAsync(CancellationToken)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsScannerProvider.OpenAsync(InputDeviceDescriptor, ScannerOpenOptions, CancellationToken)` in `src/Broiler.Input.Scanner.Windows/WindowsScannerProvider.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.Windows.WiaPropSpec` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.WiaTransferParams` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaDevMgr2` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaDevMgr2.EnumDeviceInfo(int, out IEnumWIA_DEV_INFO)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaDevMgr2.CreateDevice(int, string, out IWiaItem2)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IEnumWIA_DEV_INFO` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IEnumWIA_DEV_INFO.Next(uint, out IntPtr, out uint)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IEnumWIA_DEV_INFO.Skip(uint)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IEnumWIA_DEV_INFO.Reset()` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IEnumWIA_DEV_INFO.Clone(out IEnumWIA_DEV_INFO)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IEnumWIA_DEV_INFO.GetCount(out uint)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaPropertyStorage` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaPropertyStorage.ReadMultiple(uint, IntPtr, IntPtr)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaPropertyStorage.WriteMultiple(uint, IntPtr, IntPtr, uint)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaItem2` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaItem2.CreateChildItem(int, int, string, out IWiaItem2)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaItem2.DeleteItem(int)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaItem2.EnumChildItems(IntPtr, out IEnumWiaItem2)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaItem2.FindItemByName(int, string, out IWiaItem2)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaItem2.GetItemCategory(out Guid)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaItem2.GetItemType(out int)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IEnumWiaItem2` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IEnumWiaItem2.Next(uint, out IntPtr, out uint)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IEnumWiaItem2.Skip(uint)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IEnumWiaItem2.Reset()` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IEnumWiaItem2.Clone(out IEnumWiaItem2)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IEnumWiaItem2.GetCount(out uint)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaTransfer` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaTransfer.Download(int, IWiaTransferCallback)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaTransfer.Upload(int, IStream, IWiaTransferCallback)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaTransfer.Cancel()` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaTransferCallback` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaTransferCallback.TransferCallback(int, ref WiaTransferParams)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.IWiaTransferCallback.GetNextStream(int, string, string, out IStream)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsWiaPropertyHelper` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsWiaPropertyHelper.TryReadString(IWiaPropertyStorage, uint)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsWiaPropertyHelper.TryReadInt32(IWiaPropertyStorage, uint, out int)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsWiaPropertyHelper.TryWriteInt32(IWiaPropertyStorage, uint, int)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.Windows.WindowsWiaPropertyHelper.TryWriteGuid(IWiaPropertyStorage, uint, Guid)` in `src/Broiler.Input.Scanner.Windows/WindowsWiaLifetime.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Scanner.ScannerInputDevice` in `src/Broiler.Input.Scanner/ScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.ScannerInputDevice.CaptureStatistics` in `src/Broiler.Input.Scanner/ScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.ScannerInputDevice.SetCaptureStatistics(ScannerCaptureStatistics)` in `src/Broiler.Input.Scanner/ScannerInputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.ScannerPageLease` in `src/Broiler.Input.Scanner/ScannerPageLease.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.ScannerPageLease.Memory` in `src/Broiler.Input.Scanner/ScannerPageLease.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.ScannerPageLease.Dispose()` in `src/Broiler.Input.Scanner/ScannerPageLease.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.ScannerPreviewAdapter` in `src/Broiler.Input.Scanner/ScannerPreviewAdapter.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.ScannerPreviewAdapter.TryAcquireLatest(out ScannerPageLease?)` in `src/Broiler.Input.Scanner/ScannerPreviewAdapter.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.ScannerPreviewAdapter.Dispose()` in `src/Broiler.Input.Scanner/ScannerPreviewAdapter.cs` - Security=High, human line PENDING
- `Broiler.Input.Scanner.ScannerPreviewAdapter.OnPageReady(ScannerPageReadyEvent)` in `src/Broiler.Input.Scanner/ScannerPreviewAdapter.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsCaptureWorker<T>` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsCaptureWorker.IsStopRequested` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsCaptureWorker.Metrics` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsCaptureWorker.StartAsync(CancellationToken)` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsCaptureWorker.EnableDelivery()` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsCaptureWorker.TryEnqueue(T)` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsCaptureWorker.StopAsync(CancellationToken)` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsCaptureWorker.Dispose()` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsCaptureWorker.DisposeAsync()` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsCaptureWorker.RunCapture()` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsCaptureWorker.RunDelivery()` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsCaptureWorker.ClearQueue()` in `src/Broiler.Input.Windows/WindowsCaptureWorker.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsComApartmentScope` in `src/Broiler.Input.Windows/WindowsComApartmentScope.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsComApartmentScope.Enter(Func<int, Exception>)` in `src/Broiler.Input.Windows/WindowsComApartmentScope.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsComApartmentScope.EnterBestEffort()` in `src/Broiler.Input.Windows/WindowsComApartmentScope.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsComApartmentScope.Dispose()` in `src/Broiler.Input.Windows/WindowsComApartmentScope.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsComInterop` in `src/Broiler.Input.Windows/WindowsComInterop.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Windows.WindowsComInterop.Wrap<TInterface>(IntPtr)` in `src/Broiler.Input.Windows/WindowsComInterop.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Windows.WindowsComInterop.Release(object?)` in `src/Broiler.Input.Windows/WindowsComInterop.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsInputClock` in `src/Broiler.Input.Windows/WindowsInputClock.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsInputClock.WindowsInputClock()` in `src/Broiler.Input.Windows/WindowsInputClock.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsInputClock.GetTimestamp()` in `src/Broiler.Input.Windows/WindowsInputClock.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsInputMessageDispatcher` in `src/Broiler.Input.Windows/WindowsInputMessageDispatcher.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsInputMessageDispatcher.AddSink(IWindowsInputMessageSink)` in `src/Broiler.Input.Windows/WindowsInputMessageDispatcher.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsInputMessageDispatcher.Dispose()` in `src/Broiler.Input.Windows/WindowsInputMessageDispatcher.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsInputMessageDispatcher.OnMessageReceived(WindowsInputMessage)` in `src/Broiler.Input.Windows/WindowsInputMessageDispatcher.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsInputMessageDispatcher.RemoveSink(IWindowsInputMessageSink)` in `src/Broiler.Input.Windows/WindowsInputMessageDispatcher.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsInputMessageSubscription` in `src/Broiler.Input.Windows/WindowsInputMessageSubscription.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsInputMessageSubscription.Dispose()` in `src/Broiler.Input.Windows/WindowsInputMessageSubscription.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsRawInputReader` in `src/Broiler.Input.Windows/WindowsRawInputReader.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Windows.WindowsRawInputReader.TryRead(IntPtr, out WindowsRawInputReport)` in `src/Broiler.Input.Windows/WindowsRawInputReader.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Windows.WindowsRawInputRegistrationCoordinator` in `src/Broiler.Input.Windows/WindowsRawInputRegistrationCoordinator.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsRawInputRegistrationCoordinator.Register(WindowsRawInputDeviceKind, ushort, ushort, IntPtr, WindowsRawInputRegistrationOptions?)` in `src/Broiler.Input.Windows/WindowsRawInputRegistrationCoordinator.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsRawInputRegistrationCoordinator.Release(WindowsRawInputRegistrationLease)` in `src/Broiler.Input.Windows/WindowsRawInputRegistrationCoordinator.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsRawInputRegistrationCoordinator.RegisterNative(ushort, ushort, uint, IntPtr, string)` in `src/Broiler.Input.Windows/WindowsRawInputRegistrationCoordinator.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsRawInputRegistrationCoordinator.TryRegisterNative(ushort, ushort, uint, IntPtr, out int)` in `src/Broiler.Input.Windows/WindowsRawInputRegistrationCoordinator.cs` - Security=Critical, human line PENDING
- `Broiler.Input.Windows.WindowsRawInputRegistrationLease` in `src/Broiler.Input.Windows/WindowsRawInputRegistrationLease.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsRawInputRegistrationLease.IsDisposed` in `src/Broiler.Input.Windows/WindowsRawInputRegistrationLease.cs` - Security=High, human line PENDING
- `Broiler.Input.Windows.WindowsRawInputRegistrationLease.Dispose()` in `src/Broiler.Input.Windows/WindowsRawInputRegistrationLease.cs` - Security=High, human line PENDING
- `Broiler.Input.InputDevice` in `src/Broiler.Input/InputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.InputDevice.Dispose(bool)` in `src/Broiler.Input/InputDevice.cs` - Security=High, human line PENDING
- `Broiler.Input.InputDevice.NextEventHeader(InputTimestamp?)` in `src/Broiler.Input/InputDevice.cs` - Security=High, human line PENDING

## Falsification criteria

| Metric | Value |
|---|---:|
| Units carrying a criterion | 304 |
| Units required to carry one | 304 |
| Required and missing | 0 |

A `// Hairs-Falsified-If:` line states, at the declaration, the observation that would make
the unit wrong. `Security=High` says a unit is risky, which is a set and not a test; the
criterion is the test. It is required where `Security` is `High` or `Critical` and written
nowhere else: `dotnet tool run hairs -- assurance check --root .` names every unit that owes one and carries none, and
every unit below `High` that carries one.

The line is a comment, so it is outside every fingerprint by construction: rewording a
criterion moves no recorded value here, in a file header or in
`hairs.manifest.json`, and invalidates nothing. That is the intended reading - a
criterion is an instruction to whoever reads the unit, not part of what a review is bound to.

## Exemption

Exemption is decided by one predicate in `CSharpAssuranceScanner`, not per unit, so
that the rule is reviewable in one place rather than in several hundred.

| Case | Units |
|---|---:|
| TrivialPropertyOrAccessor | 102 |
| ParameterAssigningConstructor | 7 |
| TrivialExpressionBodiedMember | 5 |
| CompilerSuppliedRecordOrEnumMember | 82 |
| DelegatingOverrideOrOperator | 0 |
| InsideAssemblyMarker | 0 |
| FieldDeclaringStorage | 260 |
| EnumMemberOfADeclaredVocabulary | 253 |
| NamedValue | 495 |
| DeclaredInSource | 0 |

`NamedValue` is this component's choice (`"namedValues": "watched"`): a `const`
field, an enum declaration and a `static readonly` `Guid`, `IntPtr`, `UIntPtr`, `nint` or `nuint`
stated by literals alone is a value with a name and carries no decision to assess, so it
carries no annotation. It is still a unit with an entry in `hairs.manifest.json`, so a
change to its value moves a fingerprint the check compares.

## Per-unit exemptions

| Metric | Value |
|---|---:|
| Per-unit exemptions | 0 |

A per-unit `EXEMPT=<reason>` line exempts one unit by a reason a human wrote, for what the
predicate cannot see. Nothing mechanical checks that the reason is true, that it describes
the unit it sits on, or that it says anything at all, so every use is counted and named
here.

No unit in this component states a per-unit exemption.

## Files not covered

No file under a covered project's directory, and no file a covered project compiles in
through a `<Compile Include>` it states, is left out of the record.

## Change detection

`hairs.manifest.json` lists **every** code unit in the 27 covered assemblies -
2176 of them, exempt and relevant alike - with the fingerprint of its declaration.
This manifest is a change-detection record, not a review. A unit listed there is watched, not reviewed:
the entry records what the declaration's tokens hashed to when the generator last ran, and
nothing else. What the manifest adds is that a unit the exemption predicate treats as
trivial is no longer invisible: a semantic change to one moves a value in a generated file
the check compares byte for byte. `dotnet tool run hairs -- assurance check --root .` holds the manifest to the tree.

Beside the units it lists **every covered file** - 235 of them - with a
fingerprint over the complete token stream of its compilation unit. A unit entry exists only
for a declaration kind the scanner enumerates, and an enumeration is a whitelist: an
`[assembly: ...]` attribute is a member of nothing and can be in no unit at all.
Nothing in a covered file can change without something moving here, whatever kind of declaration it is. Comments are outside the stream, because a token's
text is its own characters, so the generated header above and the annotation lines below move
no file fingerprint - which is what lets one generation be a fixed point.

## Verification

The generator and the check are one computation: `dotnet tool run hairs -- assurance check --root .` works out what the
generator would write and compares it with the tree byte for byte, so a record edited by
hand, or left behind by code that moved, is reported rather than trusted.

| Mode | Command | Effect |
|---|---|---|
| Generate | `dotnet tool run hairs -- assurance generate --root .` | Fills every `Fingerprint=TBF`, refreshes a decision the code has outrun into `STALE; Previous=...`, rewrites the generated headers, `HUMAN_REVIEW.md`, `hairs.manifest.json` and this file. |
| Check | `dotnet tool run hairs -- assurance check --root .` | Reports every generated artefact that is not byte-identical to what the generator would produce, every relevant unit with no annotation, every annotation this system cannot read, every fingerprint out of date and every unit at the top of the security vocabulary without a criterion, or below it with one. |
| Release | `dotnet tool run hairs -- assurance check --root . --release` | The check, and additionally every relevant unit left in a state that blocks a release. |

The fingerprint is six hex characters - 24 bits - of SHA-256 over the declaration's token
texts, joined by single spaces. Trivia is excluded because a token's text is its own
characters and never the comments or whitespace around it, so `dotnet format` moves no
fingerprint and an annotation is never part of what it describes. The value answers whether a
unit changed since it was reviewed. It is not a collision-free identifier across units and it
is not a cryptographic commitment.
