// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   5
// Annotated:        5/5
// Exempt:           2
// Human-reviewed:   0/5
// IP risk:          Low
// Security risk:    High
// Criteria:         5/5
// Resource impact:  3/10 max
// Unverified:       5
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.Native.Linux.Input;
using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace Broiler.Input.Linux;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=DC405A
// Hairs-Falsified-If: Buffer length/offset arithmetic in pending/readBuffer overflows or drops partial evdev frames, or Poll/Read fails to handle EINTR/EAGAIN/fd closure cleanly.
// Hairs-Human:        PENDING
public sealed class LinuxEventDeviceReadLoop(LinuxEventDeviceStream stream, int pollTimeoutMilliseconds)
{
    private readonly LinuxEventDeviceStream _stream = stream ?? throw new ArgumentNullException(nameof(stream));
    private readonly int _pollTimeoutMilliseconds = pollTimeoutMilliseconds <= 0 ? 50 : pollTimeoutMilliseconds;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=3C0564
    // Hairs-Falsified-If: Buffer sizing for pending does not accommodate partial trailing bytes across reads, or loop continues after a fatal PollOnce/ReadAvailable failure.
    // Hairs-Human:        PENDING
    public void Run(Action<LinuxInputEvent> deliver, Action<InputFault> faulted, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(deliver);
        ArgumentNullException.ThrowIfNull(faulted);

        byte[] readBuffer = new byte[LinuxInputEventParser.InputEvent64Size * 64];
        byte[] pending = new byte[readBuffer.Length + LinuxInputEventParser.InputEvent64Size];
        int pendingLength = 0;

        while (!cancellationToken.IsCancellationRequested)
        {
            int pollResult = PollOnce(cancellationToken, faulted);
            if (pollResult < 0)
                return;

            if (pollResult == 0)
                continue;

            if (!ReadAvailable(readBuffer, pending, ref pendingLength, deliver, faulted, cancellationToken))
                return;
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=21D038
    // Hairs-Falsified-If: Poll passes an invalid or disposed FileDescriptor, mishandles EINTR/error revents, or reads stale GetLastPInvokeError values.
    // Hairs-Human:        PENDING
    private int PollOnce(CancellationToken cancellationToken, Action<InputFault> faulted)
    {
        LinuxNativeMethods.PollFd[] fds = [new() { Fd = _stream.FileDescriptor, Events = LinuxNativeMethods.POLLIN }];

        int result;
        do
        {
            result = LinuxNativeMethods.Poll(fds, 1, _pollTimeoutMilliseconds);
        }
        while (result < 0 && Marshal.GetLastPInvokeError() == LinuxNativeMethods.EINTR && !cancellationToken.IsCancellationRequested);

        if (cancellationToken.IsCancellationRequested)
            return 0;

        if (result < 0)
        {
            faulted(LinuxEvdevFaults.CreateFault(Marshal.GetLastPInvokeError(), "poll", _stream.EventName));
            return -1;
        }

        if ((fds[0].Revents & (LinuxNativeMethods.POLLERR | LinuxNativeMethods.POLLHUP | LinuxNativeMethods.POLLNVAL)) != 0)
        {
            faulted(LinuxEvdevFaults.CreateDeviceRemoved(_stream.EventName));
            return -1;
        }

        return result;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; Fingerprint=DEAC39
    // Hairs-Falsified-If: checked((int)read) overflows, pendingLength + byteCount exceeds pending.Length and discards valid bytes without resyncing, or Read mishandles EAGAIN/EINTR/EOF.
    // Hairs-Human:        PENDING
    private bool ReadAvailable(byte[] readBuffer, byte[] pending, ref int pendingLength, Action<LinuxInputEvent> deliver,
        Action<InputFault> faulted, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            nint read = LinuxNativeMethods.Read(_stream.FileDescriptor, readBuffer, (nuint)readBuffer.Length);
            if (read > 0)
            {
                int byteCount = checked((int)read);
                if (pendingLength + byteCount > pending.Length)
                {
                    pendingLength = 0;
                    faulted(LinuxEvdevFaults.CreateCaptureDiscontinuity(_stream.EventName));
                    continue;
                }

                Buffer.BlockCopy(readBuffer, 0, pending, pendingLength, byteCount);
                pendingLength += byteCount;
                DispatchParsedEvents(pending, ref pendingLength, deliver, faulted, cancellationToken);
                continue;
            }

            if (read == 0)
            {
                faulted(LinuxEvdevFaults.CreateDeviceRemoved(_stream.EventName));
                return false;
            }

            int errno = Marshal.GetLastPInvokeError();
            if (errno == LinuxNativeMethods.EAGAIN)
                return true;

            if (errno == LinuxNativeMethods.EINTR)
                continue;

            faulted(LinuxEvdevFaults.CreateFault(errno, "read", _stream.EventName));
            return false;
        }

        return true;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=F54C60
    // Hairs-Falsified-If: Span offset/length calculation goes out of range, consumed == 0 causes an infinite loop, or Buffer.BlockCopy corrupts trailing partial event bytes.
    // Hairs-Human:        PENDING
    private static void DispatchParsedEvents(byte[] pending, ref int pendingLength, 
        Action<LinuxInputEvent> deliver, Action<InputFault> faulted, CancellationToken cancellationToken)
    {
        int offset = 0;
        while (!cancellationToken.IsCancellationRequested && LinuxInputEventParser.TryRead64(pending.AsSpan(offset, pendingLength - offset), out LinuxInputEvent inputEvent, out int consumed))
        {
            try
            {
                deliver(inputEvent);
            }
            catch (Exception exception)
            {
                faulted(new InputFault(InputErrorCategory.Unknown, "Linux evdev input callback failed.", exception, null, "evdev"));
            }

            offset += consumed;
        }

        if (offset <= 0)
            return;

        int remaining = pendingLength - offset;
        if (remaining > 0)
            Buffer.BlockCopy(pending, offset, pending, 0, remaining);

        pendingLength = remaining;
    }
}
