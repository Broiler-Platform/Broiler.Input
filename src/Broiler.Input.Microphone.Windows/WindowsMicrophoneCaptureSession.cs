// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   18
// Annotated:        18/18
// Exempt:           17
// Human-reviewed:   0/18
// IP risk:          Low
// Security risk:    Critical
// Criteria:         10/10
// Resource impact:  5/10 max
// Unverified:       18
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.Input.Windows;
using Broiler.Native.Windows;
using Broiler.Native.Windows.Wasapi;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;

namespace Broiler.Input.Microphone.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=5; CS=7; CL=5; Fingerprint=6A20EB
// Hairs-Falsified-If: Win32 _eventHandle, CoTaskMemFree(mixFormatPointer), or COM references (IMMDevice, IAudioClient, IAudioCaptureClient) leak on error/stop, or _eventHandle races between InterruptCapture and RunCapture cleanup.
// Hairs-Human:        PENDING
[SupportedOSPlatform("windows")]
internal sealed class WindowsMicrophoneCaptureSession : IDisposable, IAsyncDisposable
{
    private const int WasapiQpcFrequency = 10_000_000;
    private const ushort WaveFormatPcm = 0x0001;
    private const ushort WaveFormatIeeeFloat = 0x0003;
    private const ushort WaveFormatExtensible = 0xFFFE;

    private readonly Lock _gate = new();
    private readonly InputDeviceDescriptor _descriptor;
    private readonly MicrophoneOpenOptions _options;
    private readonly Action<InputFault> _faulted;
    private readonly Action<MicrophoneCaptureStatistics> _statisticsChanged;
    private readonly IInputClock _clock;
    private readonly IInputDiagnosticSink _diagnostics;
    private readonly WindowsCaptureWorker<MicrophoneBufferLease> _worker;
    private readonly Lock _statisticsGate = new();

    private IntPtr _eventHandle;
    private long _capturedCount;
    private long _silentCount;
    private long _discontinuousCount;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; CS=7; CL=5; Fingerprint=2FA00C
    // Hairs-Human:        PENDING
    public WindowsMicrophoneCaptureSession(InputDeviceDescriptor descriptor, MicrophoneOpenOptions options,
        Action<MicrophoneBufferLease> deliver, Action<InputFault> faulted, Action<MicrophoneCaptureStatistics> statisticsChanged,
        IInputClock clock, IInputDiagnosticSink? diagnostics)
    {
        _descriptor = descriptor ?? throw new ArgumentNullException(nameof(descriptor));
        _options = options ?? throw new ArgumentNullException(nameof(options));
        ArgumentNullException.ThrowIfNull(deliver);
        _faulted = faulted ?? throw new ArgumentNullException(nameof(faulted));
        _statisticsChanged = statisticsChanged ?? throw new ArgumentNullException(nameof(statisticsChanged));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _diagnostics = diagnostics ?? NullInputDiagnosticSink.Shared;
        _worker = new WindowsCaptureWorker<MicrophoneBufferLease>("Broiler.Input.Microphone.Windows.WASAPI",
            _options.SessionOptions.DeliveryOptions, RunCapture, InterruptCapture, deliver, TranslateFailure,
            exception => _faulted(((InputMicrophoneException)exception).Fault), ReportCallbackFailure, PublishStatistics);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; CS=7; CL=5; Fingerprint=A431EB
    // Hairs-Human:        PENDING
    public Task StartAsync(CancellationToken cancellationToken) => _worker.StartAsync(cancellationToken);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=7; CL=5; Fingerprint=9F46EF
    // Hairs-Human:        PENDING
    public void EnableDelivery() => _worker.EnableDelivery();

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=7; CL=5; Fingerprint=59B455
    // Hairs-Human:        PENDING
    public ValueTask StopAsync(CancellationToken cancellationToken) => _worker.StopAsync(cancellationToken);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=7; CL=5; Fingerprint=0CA968
    // Hairs-Falsified-If: _worker.Dispose() returns before the capture loop terminates and releases native WASAPI/event handle resources.
    // Hairs-Human:        PENDING
    public void Dispose() => _worker.Dispose();

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=7; CL=5; Fingerprint=AE7ED7
    // Hairs-Falsified-If: _worker.DisposeAsync() completes before the capture loop terminates and releases native WASAPI/event handle resources.
    // Hairs-Human:        PENDING
    public ValueTask DisposeAsync() => _worker.DisposeAsync();

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=7; CL=5; Fingerprint=BB67A7
    // Hairs-Falsified-If: WindowsWasapiNative.SetEvent is called on an invalid or closed _eventHandle due to missing synchronization with RunCapture's CloseHandle cleanup.
    // Hairs-Human:        PENDING
    private void InterruptCapture()
    {
        lock (_gate)
        {
            if (_eventHandle != IntPtr.Zero)
                WindowsWasapiNative.SetEvent(_eventHandle);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=5; CS=7; CL=5; Fingerprint=4C928E
    // Hairs-Falsified-If: Any failure path leaks _eventHandle, mixFormatPointer (CoTaskMemFree), or COM objects (captureClient, audioClient, endpoint, enumerator), or WaitForSingleObject fails to wake on stop.
    // Hairs-Human:        PENDING
    private void RunCapture()
    {
        Interlocked.Exchange(ref _capturedCount, 0);
        Interlocked.Exchange(ref _silentCount, 0);
        Interlocked.Exchange(ref _discontinuousCount, 0);

        using WindowsComApartmentScope apartment = WindowsComApartmentScope.Enter(
            static hresult => WindowsMicrophoneFaults.CreateException(hresult, "COM initialization failed."));
        object? enumeratorObject = null;
        IMMDevice? endpoint = null;
        object? audioClientObject = null;
        IAudioClient? audioClient = null;
        object? captureClientObject = null;
        IAudioCaptureClient? captureClient = null;
        IntPtr mixFormatPointer = IntPtr.Zero;
        bool audioStarted = false;

        try
        {
            endpoint = WindowsMicrophoneEndpointEnumerator.GetDevice(_descriptor, _options.Role, out enumeratorObject);
            audioClient = ActivateAudioClient(endpoint, out audioClientObject);
            MicrophoneFormat actualFormat = GetMixFormat(audioClient, out mixFormatPointer);
            ValidatePreferredFormat(actualFormat);

            lock (_gate)
                _eventHandle = WindowsWasapiNative.CreateEventW(IntPtr.Zero, manualReset: false, initialState: false, name: null);
            if (_eventHandle == IntPtr.Zero)
                throw WindowsMicrophoneFaults.CreateException(Marshal.GetHRForLastWin32Error(), "WASAPI capture event creation failed.");

            int result = audioClient.Initialize(AudioClientShareMode.Shared, AudioClientStreamFlags.EventCallback,
                    _options.SessionOptions.RequestedLatency.Ticks, 0, mixFormatPointer, IntPtr.Zero);

            WindowsMicrophoneFaults.ThrowIfFailed(result, "WASAPI shared-mode microphone capture initialization failed.");
            WindowsMicrophoneFaults.ThrowIfFailed(audioClient.SetEventHandle(_eventHandle), "WASAPI event binding failed.");

            Guid captureClientId = WindowsWasapiNative.IAudioCaptureClientId;
            result = audioClient.GetService(ref captureClientId, out IntPtr captureClientPointer);

            WindowsMicrophoneFaults.ThrowIfFailed(result, "WASAPI capture client activation failed.");

            captureClient = WindowsComInterop.Wrap<IAudioCaptureClient>(captureClientPointer)
                ?? throw WindowsMicrophoneFaults.CreateException(unchecked((int)0x80004002), "WASAPI capture client interface activation failed.");
            captureClientObject = captureClient;

            WindowsMicrophoneFaults.ThrowIfFailed(audioClient.Start(), "WASAPI microphone capture start failed.");
            audioStarted = true;
            _worker.SignalStarted();

            while (!_worker.IsStopRequested)
            {
                uint waitResult = WindowsWasapiNative.WaitForSingleObject(_eventHandle, 250);

                if (waitResult == WindowsWasapiNative.WAIT_TIMEOUT)
                    continue;

                if (waitResult == WindowsWasapiNative.WAIT_FAILED)
                    throw WindowsMicrophoneFaults.CreateException(Marshal.GetHRForLastWin32Error(), "WASAPI capture wait failed.");

                ReadAvailablePackets(captureClient, actualFormat);
            }
        }
        finally
        {
            if (audioStarted && audioClient is not null)
                audioClient.Stop();

            lock (_gate)
            {
                if (_eventHandle != IntPtr.Zero)
                {
                    WindowsWasapiNative.CloseHandle(_eventHandle);
                    _eventHandle = IntPtr.Zero;
                }
            }

            if (mixFormatPointer != IntPtr.Zero)
                ComNative.CoTaskMemFree(mixFormatPointer);

            WindowsComInterop.Release(captureClientObject);
            WindowsComInterop.Release(audioClientObject);
            WindowsComInterop.Release(endpoint);
            WindowsComInterop.Release(enumeratorObject);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; CS=7; CL=5; Fingerprint=310ED2
    // Hairs-Falsified-If: endpoint.Activate outputs a non-zero COM interface pointer that leaks when WindowsComInterop.Wrap<IAudioClient> returns null or throws.
    // Hairs-Human:        PENDING
    private static IAudioClient ActivateAudioClient(IMMDevice endpoint, out object? audioClientObject)
    {
        Guid audioClientId = WindowsWasapiNative.IAudioClientId;
        int result = endpoint.Activate(ref audioClientId, ComNative.CLSCTX_INPROC_SERVER,
                IntPtr.Zero, out IntPtr audioClientPointer);

        WindowsMicrophoneFaults.ThrowIfFailed(result, "WASAPI audio client activation failed.");

        IAudioClient audioClient = WindowsComInterop.Wrap<IAudioClient>(audioClientPointer)
            ?? throw WindowsMicrophoneFaults.CreateException(unchecked((int)0x80004002), "WASAPI audio client interface activation failed.");

        audioClientObject = audioClient;
        return audioClient;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; CS=7; CL=5; Fingerprint=983FF4
    // Hairs-Falsified-If: Marshal.PtrToStructure reads past the native WaveFormat allocation when FormatTag is WaveFormatExtensible, or formatPointer leaks on exception.
    // Hairs-Human:        PENDING
    private static MicrophoneFormat GetMixFormat(IAudioClient audioClient, out IntPtr formatPointer)
    {
        WindowsMicrophoneFaults.ThrowIfFailed(audioClient.GetMixFormat(out formatPointer), "WASAPI mix-format lookup failed.");
        WaveFormatEx waveFormat = Marshal.PtrToStructure<WaveFormatEx>(formatPointer);

        ushort bitsPerSample = waveFormat.BitsPerSample;
        ushort formatTag = waveFormat.FormatTag;
        Guid subFormat = Guid.Empty;

        if (waveFormat.FormatTag == WaveFormatExtensible)
        {
            WaveFormatExtensible extensible = Marshal.PtrToStructure<WaveFormatExtensible>(formatPointer);
            bitsPerSample = extensible.ValidBitsPerSample == 0
                ? extensible.Format.BitsPerSample
                : extensible.ValidBitsPerSample;
            formatTag = extensible.Format.FormatTag;
            subFormat = extensible.SubFormat;
        }

        MicrophoneSampleFormat sampleFormat = ToSampleFormat(formatTag, bitsPerSample, subFormat);
        return new MicrophoneFormat(checked((int)waveFormat.SamplesPerSec), waveFormat.Channels,
            bitsPerSample, sampleFormat);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=367F6D
    // Hairs-Human:        PENDING
    private static MicrophoneSampleFormat ToSampleFormat(ushort formatTag, ushort bitsPerSample, Guid subFormat)
    {
        if (formatTag == WaveFormatIeeeFloat || subFormat == WindowsWasapiNative.IeeeFloatSubFormat)
            return bitsPerSample == 32 ? MicrophoneSampleFormat.Float32 : MicrophoneSampleFormat.Unknown;

        if (formatTag == WaveFormatPcm || subFormat == WindowsWasapiNative.PcmSubFormat)
        {
            return bitsPerSample switch
            {
                16 => MicrophoneSampleFormat.Pcm16,
                24 => MicrophoneSampleFormat.Pcm24,
                32 => MicrophoneSampleFormat.Pcm32,
                _ => MicrophoneSampleFormat.Unknown,
            };
        }

        return MicrophoneSampleFormat.Unknown;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=7; CL=5; Fingerprint=7A0491
    // Hairs-Human:        PENDING
    private void ValidatePreferredFormat(MicrophoneFormat actualFormat)
    {
        MicrophoneFormat? preferred = _options.PreferredFormat;
        if (preferred is null)
            return;

        if (preferred.SampleRate == actualFormat.SampleRate &&
            preferred.ChannelCount == actualFormat.ChannelCount &&
            preferred.BitsPerSample == actualFormat.BitsPerSample &&
            preferred.SampleFormat == actualFormat.SampleFormat)
        {
            return;
        }

        throw WindowsMicrophoneFaults.CreateException(
            WindowsWasapiNative.AUDCLNT_E_UNSUPPORTED_FORMAT,
            $"Requested microphone format {preferred.SampleRate} Hz/{preferred.ChannelCount} ch/{preferred.BitsPerSample} bit is not the shared-mode mix format.");
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; CS=7; CL=5; Fingerprint=311EB8
    // Hairs-Falsified-If: IAudioCaptureClient.GetBuffer succeeds and ReleaseBuffer(framesToRead) is skipped or given a mismatched frame count, or AUDCLNT_E_DEVICE_INVALIDATED is mishandled.
    // Hairs-Human:        PENDING
    private void ReadAvailablePackets(IAudioCaptureClient captureClient, MicrophoneFormat format)
    {
        while (!_worker.IsStopRequested)
        {
            int packetResult = captureClient.GetNextPacketSize(out uint framesInNextPacket);
            if (packetResult == WindowsWasapiNative.AUDCLNT_E_DEVICE_INVALIDATED)
                throw WindowsMicrophoneFaults.CreateException(packetResult, "The microphone endpoint was invalidated.");
            WindowsMicrophoneFaults.ThrowIfFailed(packetResult, "WASAPI capture packet-size query failed.");

            if (framesInNextPacket == 0)
                break;

            int bufferResult = captureClient.GetBuffer(out IntPtr data, out uint framesToRead, out AudioClientBufferFlags flags,
                out ulong devicePosition, out ulong qpcPosition);

            if (bufferResult == WindowsWasapiNative.AUDCLNT_E_DEVICE_INVALIDATED)
                throw WindowsMicrophoneFaults.CreateException(bufferResult, "The microphone endpoint was invalidated.");

            WindowsMicrophoneFaults.ThrowIfFailed(bufferResult, "WASAPI capture packet read failed.");

            try
            {
                CapturePacket(data, framesToRead, flags, devicePosition, qpcPosition, format);
            }
            finally
            {
                WindowsMicrophoneFaults.ThrowIfFailed(captureClient.ReleaseBuffer(framesToRead), "WASAPI capture packet release failed.");
            }
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; CS=7; CL=5; Fingerprint=5378DF
    // Hairs-Falsified-If: checked((int)framesToRead * format.BytesPerFrame) overflows or exceeds the native WASAPI buffer length behind data during Marshal.Copy.
    // Hairs-Human:        PENDING
    private void CapturePacket(IntPtr data, uint framesToRead, AudioClientBufferFlags flags,
        ulong devicePosition, ulong qpcPosition, MicrophoneFormat format)
    {
        bool silent = (flags & AudioClientBufferFlags.Silent) != 0;
        bool discontinuous = (flags & AudioClientBufferFlags.DataDiscontinuity) != 0;
        bool timestampError = (flags & AudioClientBufferFlags.TimestampError) != 0;

        if (silent && !_options.SessionOptions.ReportSilence)
            return;

        int byteCount = checked((int)framesToRead * format.BytesPerFrame);
        byte[] buffer = new byte[byteCount];

        if (!silent && data != IntPtr.Zero && byteCount > 0)
            Marshal.Copy(data, buffer, 0, byteCount);

        MicrophoneBufferFlags microphoneFlags = MicrophoneBufferFlags.None;

        if (silent)
            microphoneFlags |= MicrophoneBufferFlags.Silent;

        if (discontinuous && _options.SessionOptions.ReportDiscontinuities)
            microphoneFlags |= MicrophoneBufferFlags.Discontinuous;

        if (timestampError)
            microphoneFlags |= MicrophoneBufferFlags.TimestampError;

        InputTimestamp timestamp = qpcPosition > 0 && !timestampError
            ? new InputTimestamp(checked((long)Math.Min(qpcPosition, long.MaxValue)), WasapiQpcFrequency, "Windows.WASAPI.QPC")
            : _clock.GetTimestamp();

        MicrophoneBufferLease lease = new(buffer, format, timestamp, checked((long)Math.Min(devicePosition, long.MaxValue)), microphoneFlags);

        Interlocked.Increment(ref _capturedCount);

        if (silent)
            Interlocked.Increment(ref _silentCount);

        if (discontinuous)
            Interlocked.Increment(ref _discontinuousCount);

        _worker.TryEnqueue(lease);

        PublishStatistics();
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=7; CL=5; Fingerprint=C7D75D
    // Hairs-Falsified-If: Invoking _statisticsChanged while holding _statisticsGate deadlocks on reentrant calls or reads inconsistent snapshot metrics against atomic counters.
    // Hairs-Human:        PENDING
    private void PublishStatistics()
    {
        lock (_statisticsGate)
        {
            InputDeliveryMetrics metrics = _worker.Metrics;
            _statisticsChanged(new MicrophoneCaptureStatistics(Interlocked.Read(ref _capturedCount), metrics.DequeuedCount,
                metrics.DroppedNewestCount, metrics.DroppedOldestCount, Interlocked.Read(ref _silentCount), Interlocked.Read(ref _discontinuousCount), metrics.QueueDepth));
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=7; CL=5; Fingerprint=99E5E9
    // Hairs-Human:        PENDING
    private static Exception TranslateFailure(Exception exception) => exception is InputMicrophoneException
        ? exception
        : new InputMicrophoneException(new InputFault(InputErrorCategory.NativeFailure,
            "WASAPI microphone capture failed.", exception, nativeFacility: "WASAPI"));

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=7; CL=5; Fingerprint=84B8AF
    // Hairs-Human:        PENDING
    private void ReportCallbackFailure(Exception exception) =>
        _diagnostics.Write(new InputDiagnosticEvent(InputDiagnosticLevel.Error, "microphone.callback.failed",
            _clock.GetTimestamp(), _descriptor.Id, InputErrorCategory.NativeFailure,
            new Dictionary<string, string>
            {
                ["exception"] = exception.GetType().FullName ?? exception.GetType().Name,
                ["message"] = exception.Message,
            }));
}
