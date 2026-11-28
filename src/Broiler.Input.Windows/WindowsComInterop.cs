// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           0
// Human-reviewed:   0/3
// IP risk:          Low
// Security risk:    Critical
// Criteria:         3/3
// Resource impact:  3/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.Native.Windows;
using System;
using System.Runtime.Versioning;

namespace Broiler.Input.Windows;

/// <summary>
/// Bridges raw COM pointers into the source-generated interop of Broiler.Native.Windows.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=B11252
// Hairs-Falsified-If: Raw COM pointer wrapping leaks an IUnknown reference on cast failure/exception or releases a pointer not owned by the caller.
// Hairs-Human:        PENDING
[SupportedOSPlatform("windows")]
internal static class WindowsComInterop
{
    /// <summary>
    /// Wraps a raw interface pointer the caller owns and releases that reference: the wrapper
    /// holds its own. Returns <see langword="null"/> for a null pointer or when the object does
    /// not implement <typeparamref name="TInterface"/>.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=3C5134
    // Hairs-Falsified-If: ReleaseIUnknown(pointer) is skipped on non-null pointer or called when GetOrCreateComObject does not AddRef, causing leaks or use-after-free.
    // Hairs-Human:        PENDING
    public static TInterface? Wrap<TInterface>(IntPtr pointer) where TInterface : class
    {
        if (pointer == IntPtr.Zero)
            return null;

        try
        {
            return ComNative.GetOrCreateComObject<TInterface>(pointer);
        }
        catch (InvalidCastException)
        {
            return null;
        }
        finally
        {
            ComNative.ReleaseIUnknown(pointer);
        }
    }

    /// <summary>
    /// Releases a COM object early where the interop allows it. Source-generated wrappers are
    /// cached per COM identity and released by their finalizer, so this is a no-op for them.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=3C0046
    // Hairs-Falsified-If: Release passes null or an invalid/non-COM object to ComNative.ReleaseComObject when not guarded or mishandles early COM release semantics.
    // Hairs-Human:        PENDING
    public static void Release(object? value)
    {
        if (value is not null)
            ComNative.ReleaseComObject(value);
    }
}
