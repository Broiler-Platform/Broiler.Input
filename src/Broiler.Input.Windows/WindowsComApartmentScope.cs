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
// Security risk:    High
// Criteria:         4/4
// Resource impact:  3/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.Native.Windows;
using System;
using System.Runtime.Versioning;

namespace Broiler.Input.Windows;

/// <summary>
/// Manages a thread's COM apartment initialization scope across Windows input providers.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=4067EF
// Hairs-Falsified-If: CoUninitialize is skipped, called more than once, or called when CoInitializeEx returned RPC_E_CHANGED_MODE or failed.
// Hairs-Human:        PENDING
[SupportedOSPlatform("windows")]
internal sealed class WindowsComApartmentScope : IDisposable
{
    private bool _shouldUninitialize;

    private WindowsComApartmentScope(bool shouldUninitialize) => _shouldUninitialize = shouldUninitialize;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=4036EB
    // Hairs-Falsified-If: CoInitializeEx HRESULT handling treats RPC_E_CHANGED_MODE as owning uninitialization or fails to throw on other failure HRESULTs.
    // Hairs-Human:        PENDING
    public static WindowsComApartmentScope Enter(Func<int, Exception> createException)
    {
        ArgumentNullException.ThrowIfNull(createException);

        int result = ComNative.CoInitializeEx(IntPtr.Zero, ComNative.COINIT_MULTITHREADED);

        if (result == ComNative.S_OK || result == ComNative.S_FALSE)
            return new WindowsComApartmentScope(shouldUninitialize: true);

        if (result == ComNative.RPC_E_CHANGED_MODE)
            return new WindowsComApartmentScope(shouldUninitialize: false);

        throw createException(result);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=3CDE17
    // Hairs-Falsified-If: _shouldUninitialize is true when CoInitializeEx fails or returns RPC_E_CHANGED_MODE, causing an unbalanced CoUninitialize.
    // Hairs-Human:        PENDING
    public static WindowsComApartmentScope EnterBestEffort()
    {
        int result = ComNative.CoInitializeEx(IntPtr.Zero, ComNative.COINIT_MULTITHREADED);
        return new WindowsComApartmentScope(shouldUninitialize: result is ComNative.S_OK or ComNative.S_FALSE);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=108EE7
    // Hairs-Falsified-If: Dispose calls CoUninitialize multiple times or invokes it when _shouldUninitialize is false.
    // Hairs-Human:        PENDING
    public void Dispose()
    {
        if (!_shouldUninitialize)
            return;

        _shouldUninitialize = false;
        ComNative.CoUninitialize();
    }
}
