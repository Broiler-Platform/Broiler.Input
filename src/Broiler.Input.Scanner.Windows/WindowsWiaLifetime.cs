// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   47
// Annotated:        47/47
// Exempt:           87
// Human-reviewed:   0/47
// IP risk:          Low
// Security risk:    Critical
// Criteria:         39/39
// Resource impact:  3/10 max
// Unverified:       47
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.Native.Windows;
using Broiler.Native.Windows.Wasapi;
using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Runtime.Versioning;

namespace Broiler.Input.Scanner.Windows;

// Hairs-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=A5148C
// Hairs-Human:        PENDING
internal static class WindowsWiaConstants
{
    public const int WIA_DEVINFO_ENUM_ALL = 0x0000000F;
    public const int WIA_DEVINFO_ENUM_LOCAL = 0x00000010;

    public const int StiDeviceTypeDefault = 0;
    public const int StiDeviceTypeScanner = 1;

    public const uint PRSPEC_PROPID = 1;
    public const uint CLSCTX_LOCAL_SERVER = 0x4;

    public const ushort VT_I4 = 3;
    public const ushort VT_UI4 = 19;
    public const ushort VT_BSTR = 8;
    public const ushort VT_LPWSTR = 31;
    public const ushort VT_CLSID = 72;

    // Device Information Properties (wiadef.h)
    public const uint WIA_DIP_DEV_ID = 2;
    public const uint WIA_DIP_VEND_DESC = 3;
    public const uint WIA_DIP_DEV_DESC = 4;
    public const uint WIA_DIP_DEV_TYPE = 5;
    public const uint WIA_DIP_DEV_NAME = 7;

    // Scanner Device & Item Properties (wiadef.h)
    public const uint WIA_DPS_HORIZONTAL_BED_SIZE = 3074;
    public const uint WIA_DPS_VERTICAL_BED_SIZE = 3075;
    public const uint WIA_DPS_DOCUMENT_HANDLING_CAPABILITIES = 3086;
    public const uint WIA_DPS_DOCUMENT_HANDLING_STATUS = 3087;
    public const uint WIA_DPS_DOCUMENT_HANDLING_SELECT = 3088;
    public const uint WIA_DPS_PAGES = 3096;

    public const uint WIA_IPA_ITEM_NAME = 4098;
    public const uint WIA_IPA_FULL_ITEM_NAME = 4099;
    public const uint WIA_IPA_ITEM_FLAGS = 4101;
    public const uint WIA_IPA_DATATYPE = 4103;
    public const uint WIA_IPA_DEPTH = 4104;
    public const uint WIA_IPA_FORMAT = 4106;
    public const uint WIA_IPA_PIXELS_PER_LINE = 4112;
    public const uint WIA_IPA_BYTES_PER_LINE = 4113;
    public const uint WIA_IPA_NUMBER_OF_LINES = 4114;
    public const uint WIA_IPA_ITEM_CATEGORY = 4125;

    public const uint WIA_IPS_XRES = 6147;
    public const uint WIA_IPS_YRES = 6148;
    public const uint WIA_IPS_XPOS = 6149;
    public const uint WIA_IPS_YPOS = 6150;
    public const uint WIA_IPS_XEXTENT = 6151;
    public const uint WIA_IPS_YEXTENT = 6152;
    public const uint WIA_IPS_BRIGHTNESS = 6154;
    public const uint WIA_IPS_CONTRAST = 6155;

    // Document Handling Flags
    public const int FEEDER = 0x001;
    public const int FLATBED = 0x002;
    public const int DUPLEX = 0x004;
    public const int AUTO_SOURCE = 0x8000;

    // Data Types (WIA_IPA_DATATYPE)
    public const int WIA_DATA_THRESHOLD = 0;
    public const int WIA_DATA_GRAYSCALE = 2;
    public const int WIA_DATA_COLOR = 3;

    // Transfer callback messages
    public const int WIA_TRANSFER_MSG_STATUS = 0x00001;
    public const int WIA_TRANSFER_MSG_END_OF_STREAM = 0x00002;
    public const int WIA_TRANSFER_MSG_END_OF_TRANSFER = 0x00003;
    public const int WIA_TRANSFER_MSG_DEVICE_STATUS = 0x00005;
    public const int WIA_TRANSFER_MSG_NEW_PAGE = 0x00006;

    // WIA HRESULTs (Facility 33 = 0x80210000)
    public const int WIA_ERROR_GENERAL_ERROR = unchecked((int)0x80210001);
    public const int WIA_ERROR_PAPER_JAM = unchecked((int)0x80210002);
    public const int WIA_ERROR_PAPER_EMPTY = unchecked((int)0x80210003);
    public const int WIA_ERROR_PAPER_PROBLEM = unchecked((int)0x80210004);
    public const int WIA_ERROR_OFFLINE = unchecked((int)0x80210005);
    public const int WIA_ERROR_BUSY = unchecked((int)0x80210006);
    public const int WIA_ERROR_WARMING_UP = unchecked((int)0x80210007);
    public const int WIA_ERROR_USER_INTERVENTION = unchecked((int)0x80210008);
    public const int WIA_ERROR_ITEM_DELETED = unchecked((int)0x80210009);
    public const int WIA_ERROR_DEVICE_COMMUNICATION = unchecked((int)0x8021000A);
    public const int WIA_ERROR_INVALID_COMMAND = unchecked((int)0x8021000B);
    public const int WIA_ERROR_INCORRECT_HARDWARE_SETTING = unchecked((int)0x8021000C);
    public const int WIA_ERROR_DEVICE_LOCKED = unchecked((int)0x8021000D);
    public const int WIA_ERROR_EXCEPTION_IN_DRIVER = unchecked((int)0x8021000E);
    public const int WIA_ERROR_INVALID_DRIVER_RESPONSE = unchecked((int)0x8021000F);
    public const int WIA_ERROR_COVER_OPEN = unchecked((int)0x80210010);
    public const int WIA_ERROR_LAMP_OFF = unchecked((int)0x80210011);
    public const int WIA_ERROR_MULTI_FEED = unchecked((int)0x80210014);
    public const int WIA_S_NO_DEVICE_AVAILABLE = unchecked((int)0x80210015);
    public const int REGDB_E_CLASSNOTREG = unchecked((int)0x80040154);

    public static readonly Guid ClsidWiaDevMgr2 = new("B6C292BC-7C88-41EE-8B54-8EC92617E599");
    public static readonly Guid IidIWiaDevMgr2 = new("79C07CF1-CBDD-41EE-8EC3-F00080CADA7A");
    public static readonly Guid IidIWiaPropertyStorage = new("98B5E8A0-29CC-491A-AAC0-E6DB4FDCCEB6");
    public static readonly Guid IidIWiaTransfer = new("C39D6942-2F4E-4D04-92FE-4EF4D3A1DE5A");

    public static readonly Guid WiaImgFmt_RAW = new("B96B3CA9-0728-11D3-9D7B-0000F81EF32E");
    public static readonly Guid WiaImgFmt_MEMORYBMP = new("B96B3CAA-0728-11D3-9D7B-0000F81EF32E");
    public static readonly Guid WiaImgFmt_BMP = new("B96B3CAB-0728-11D3-9D7B-0000F81EF32E");

    public static readonly Guid WiaItemCategoryFlatbed = new("FB607B1F-43F3-488B-855B-FB703EC342A6");
    public static readonly Guid WiaItemCategoryFeeder = new("FE131934-F84C-42AD-8DA4-6129CDDD7288");
}

// Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; Fingerprint=A6B176
// Hairs-Falsified-If: Sequential layout or IntPtr Value sizing mismatches the native Windows PROPSPEC struct passed by pointer to IWiaPropertyStorage.
// Hairs-Human:        PENDING
[StructLayout(LayoutKind.Sequential)]
internal struct WiaPropSpec
{
    public uint Kind;
    public IntPtr Value;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=85234F
    // Hairs-Human:        PENDING
    public static WiaPropSpec FromPropertyId(uint propertyId) => new()
    {
        Kind = WindowsWiaConstants.PRSPEC_PROPID,
        Value = (IntPtr)propertyId,
    };
}

// Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=0; Fingerprint=838791
// Hairs-Falsified-If: Sequential layout or field types/sizes mismatch the native Windows WIA_TRANSFER_PARAMS struct passed by reference across COM.
// Hairs-Human:        PENDING
[StructLayout(LayoutKind.Sequential)]
internal struct WiaTransferParams
{
    public int Message;
    public int PercentComplete;
    public ulong TransferredBytes;
    public int ErrorStatus;
}

// Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=E84EC4
// Hairs-Falsified-If: COM IID or method vtable declarations diverge from the native IWiaDevMgr2 interface definition in wia_lh.h.
// Hairs-Human:        PENDING
[GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16)]
[Guid("79C07CF1-CBDD-41EE-8EC3-F00080CADA7A")]
internal partial interface IWiaDevMgr2
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=4CDAE7
    // Hairs-Falsified-If: Vtable slot, PreserveSig, or parameter marshaling mismatches native IWiaDevMgr2::EnumDeviceInfo, or returned IEnumWIA_DEV_INFO is leaked.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int EnumDeviceInfo(int flags, out IEnumWIA_DEV_INFO enumDevInfo);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=25B59C
    // Hairs-Falsified-If: BSTR deviceId marshaling, vtable slot, or out IWiaItem2 COM ownership mismatches native IWiaDevMgr2::CreateDevice.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int CreateDevice(int flags, [MarshalAs(UnmanagedType.BStr)] string deviceId, out IWiaItem2 rootItem);
}

// Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=8B8545
// Hairs-Falsified-If: COM IID or vtable method ordering diverges from native IEnumWIA_DEV_INFO in wia_lh.h.
// Hairs-Human:        PENDING
[GeneratedComInterface]
[Guid("5E38B83C-8CF1-11D1-BF92-0060081ED811")]
internal partial interface IEnumWIA_DEV_INFO
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=0BA763
    // Hairs-Falsified-If: Count exceeds 1 with single out IntPtr buffer causing native write overflow, or caller fails to release returned COM pointers.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int Next(uint count, out IntPtr propertyStorage, out uint fetched);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=1; Fingerprint=7524B9
    // Hairs-Falsified-If: Vtable slot or PreserveSig calling convention mismatches native IEnumWIA_DEV_INFO::Skip.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int Skip(uint count);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=1; Fingerprint=C17181
    // Hairs-Falsified-If: Vtable slot or PreserveSig calling convention mismatches native IEnumWIA_DEV_INFO::Reset.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int Reset();

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=687FC7
    // Hairs-Falsified-If: Vtable slot or COM out parameter marshaling mismatches native IEnumWIA_DEV_INFO::Clone.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int Clone(out IEnumWIA_DEV_INFO cloned);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=1; Fingerprint=9DEF9C
    // Hairs-Falsified-If: Vtable slot or out uint parameter marshaling mismatches native IEnumWIA_DEV_INFO::GetCount.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int GetCount(out uint count);
}

// Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=3282C7
// Hairs-Falsified-If: COM IID or vtable method ordering diverges from native IWiaPropertyStorage in wia_lh.h.
// Hairs-Human:        PENDING
[GeneratedComInterface]
[Guid("98B5E8A0-29CC-491A-AAC0-E6DB4FDCCEB6")]
internal partial interface IWiaPropertyStorage
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=83E799
    // Hairs-Falsified-If: Raw specs/values IntPtr buffers are undersized for count or vtable signature mismatches native IWiaPropertyStorage::ReadMultiple.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int ReadMultiple(uint count, IntPtr specs, IntPtr values);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=7491FB
    // Hairs-Falsified-If: Raw specs/values IntPtr buffers are undersized for count or vtable signature mismatches native IWiaPropertyStorage::WriteMultiple.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int WriteMultiple(uint count, IntPtr specs, IntPtr values, uint propidNameFirst);
}

// Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=4641AB
// Hairs-Falsified-If: COM IID or vtable slot ordering diverges from native IWiaItem2 (notably missing GetRootItem/EnumRegisterEventInfo/PostEvent before GetItemType).
// Hairs-Human:        PENDING
[GeneratedComInterface]
[Guid("6CBA0075-1287-407D-9B77-CF0E030435CC")]
internal partial interface IWiaItem2
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=3F7F7E
    // Hairs-Falsified-If: Vtable slot, BSTR marshaling, or out IWiaItem2 ownership mismatches native IWiaItem2::CreateChildItem.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int CreateChildItem(int itemFlags, int creationFlags, [MarshalAs(UnmanagedType.BStr)] string itemName, out IWiaItem2 childItem);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=2; Fingerprint=D07BC3
    // Hairs-Falsified-If: Vtable slot or PreserveSig signature mismatches native IWiaItem2::DeleteItem.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int DeleteItem(int flags);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=824F35
    // Hairs-Falsified-If: categoryGuid IntPtr is invalid when non-zero or vtable signature/ownership mismatches native IWiaItem2::EnumChildItems.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int EnumChildItems(IntPtr categoryGuid, out IEnumWiaItem2 enumItems);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=AFA0B1
    // Hairs-Falsified-If: Vtable slot, BSTR marshaling, or out IWiaItem2 ownership mismatches native IWiaItem2::FindItemByName.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int FindItemByName(int flags, [MarshalAs(UnmanagedType.BStr)] string fullItemName, out IWiaItem2 item);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=1; Fingerprint=47BA62
    // Hairs-Falsified-If: Vtable slot or out Guid marshaling mismatches native IWiaItem2::GetItemCategory.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int GetItemCategory(out Guid itemCategoryGuid);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=1; Fingerprint=9068E8
    // Hairs-Falsified-If: Vtable slot index mismatches native IWiaItem2::GetItemType because preceding native slots GetRootItem/EnumRegisterEventInfo/PostEvent are omitted.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int GetItemType(out int itemType);
}

// Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=1F4C45
// Hairs-Falsified-If: COM IID or vtable method ordering diverges from native IEnumWiaItem2 in wia_lh.h.
// Hairs-Human:        PENDING
[GeneratedComInterface]
[Guid("59970AF4-CD0D-44D9-AB24-52295630E582")]
internal partial interface IEnumWiaItem2
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=2F61EC
    // Hairs-Falsified-If: Count exceeds 1 with single out IntPtr buffer causing native write overflow, or caller fails to release returned COM pointers.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int Next(uint count, out IntPtr item, out uint fetched);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=1; Fingerprint=7524B9
    // Hairs-Falsified-If: Vtable slot or PreserveSig calling convention mismatches native IEnumWiaItem2::Skip.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int Skip(uint count);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=1; Fingerprint=C17181
    // Hairs-Falsified-If: Vtable slot or PreserveSig calling convention mismatches native IEnumWiaItem2::Reset.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int Reset();

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=55BC7F
    // Hairs-Falsified-If: Vtable slot or COM out parameter marshaling mismatches native IEnumWiaItem2::Clone.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int Clone(out IEnumWiaItem2 cloned);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=1; Fingerprint=9DEF9C
    // Hairs-Falsified-If: Vtable slot or out uint parameter marshaling mismatches native IEnumWiaItem2::GetCount.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int GetCount(out uint count);
}

// Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=B4487D
// Hairs-Falsified-If: COM IID or vtable method ordering diverges from native IWiaTransfer in wia_lh.h.
// Hairs-Human:        PENDING
[GeneratedComInterface]
[Guid("C39D6942-2F4E-4D04-92FE-4EF4D3A1DE5A")]
internal partial interface IWiaTransfer
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=6EE19C
    // Hairs-Falsified-If: Vtable slot or IWiaTransferCallback COM marshaling mismatches native IWiaTransfer::Download.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int Download(int flags, IWiaTransferCallback callback);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=F5E17C
    // Hairs-Falsified-If: Vtable slot, IStream, or IWiaTransferCallback COM marshaling mismatches native IWiaTransfer::Upload.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int Upload(int flags, IStream source, IWiaTransferCallback callback);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=1; Fingerprint=27B666
    // Hairs-Falsified-If: Vtable slot or PreserveSig signature mismatches native IWiaTransfer::Cancel.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int Cancel();
}

// Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=7CC1FD
// Hairs-Falsified-If: COM IID or vtable method ordering diverges from native IWiaTransferCallback in wia_lh.h.
// Hairs-Human:        PENDING
[GeneratedComInterface]
[Guid("27D4EA4F-5D06-4095-8E0F-ECE2E6E2D24E")]
internal partial interface IWiaTransferCallback
{
    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=2; Fingerprint=EC25C3
    // Hairs-Falsified-If: By-ref WiaTransferParams layout or vtable slot mismatches native IWiaTransferCallback::TransferCallback.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int TransferCallback(int flags, ref WiaTransferParams transferParams);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=3; Fingerprint=9973BF
    // Hairs-Falsified-If: BSTR string marshaling or out IStream COM ownership mismatches native IWiaTransferCallback::GetNextStream.
    // Hairs-Human:        PENDING
    [PreserveSig]
    int GetNextStream(int flags, [MarshalAs(UnmanagedType.BStr)] string itemName,
        [MarshalAs(UnmanagedType.BStr)] string fullItemName, out IStream destination);
}

// Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=291139
// Hairs-Falsified-If: Any helper passes a misaligned stack pointer/VARTYPE to IWiaPropertyStorage or leaks native PropVariant allocations on return or exception.
// Hairs-Human:        PENDING
[SupportedOSPlatform("windows")]
internal static class WindowsWiaPropertyHelper
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=164151
    // Hairs-Falsified-If: PropVariantClear is skipped when ValueType is non-zero, or PointerValue is dereferenced as BSTR/LPWSTR when invalid.
    // Hairs-Human:        PENDING
    public static unsafe string? TryReadString(IWiaPropertyStorage storage, uint propertyId)
    {
        WiaPropSpec spec = WiaPropSpec.FromPropertyId(propertyId);
        PropVariant value = default;

        try
        {
            int result = storage.ReadMultiple(1, (IntPtr)(&spec), (IntPtr)(&value));
            if (result != ComNative.S_OK || value.PointerValue == IntPtr.Zero)
                return null;

            return value.ValueType switch
            {
                WindowsWiaConstants.VT_BSTR => Marshal.PtrToStringBSTR(value.PointerValue),
                WindowsWiaConstants.VT_LPWSTR => Marshal.PtrToStringUni(value.PointerValue),
                _ => null,
            };
        }
        finally
        {
            if (value.ValueType != 0)
                _ = WindowsWasapiNative.PropVariantClear(ref value);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=C6B1D4
    // Hairs-Falsified-If: PropVariantClear is skipped when ValueType is non-zero, or ReadMultiple writes a non-32-bit value or wrong VARTYPE.
    // Hairs-Human:        PENDING
    public static unsafe bool TryReadInt32(IWiaPropertyStorage storage, uint propertyId, out int intValue)
    {
        intValue = 0;
        WiaPropSpec spec = WiaPropSpec.FromPropertyId(propertyId);
        PropVariant value = default;

        try
        {
            int result = storage.ReadMultiple(1, (IntPtr)(&spec), (IntPtr)(&value));
            if (result != ComNative.S_OK)
                return false;

            if (value.ValueType is WindowsWiaConstants.VT_I4 or WindowsWiaConstants.VT_UI4)
            {
                intValue = unchecked((int)value.PointerValue.ToInt64());
                return true;
            }

            return false;
        }
        finally
        {
            if (value.ValueType != 0)
                _ = WindowsWasapiNative.PropVariantClear(ref value);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=E797A6
    // Hairs-Falsified-If: PropVariant PointerValue union offset differs from native lVal or WriteMultiple accesses out-of-bounds beyond the stack PropVariant.
    // Hairs-Human:        PENDING
    public static unsafe bool TryWriteInt32(IWiaPropertyStorage storage, uint propertyId, int intValue)
    {
        WiaPropSpec spec = WiaPropSpec.FromPropertyId(propertyId);
        PropVariant value = new()
        {
            ValueType = WindowsWiaConstants.VT_I4,
            PointerValue = new IntPtr(intValue),
        };

        int result = storage.WriteMultiple(1, (IntPtr)(&spec), (IntPtr)(&value), 2);
        return result >= 0;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=F2789B
    // Hairs-Falsified-If: PropVariant VT_CLSID puuid offset differs from PointerValue or WriteMultiple retains the stack pointer to guidValue after returning.
    // Hairs-Human:        PENDING
    public static unsafe bool TryWriteGuid(IWiaPropertyStorage storage, uint propertyId, Guid guidValue)
    {
        WiaPropSpec spec = WiaPropSpec.FromPropertyId(propertyId);
        PropVariant value = new()
        {
            ValueType = WindowsWiaConstants.VT_CLSID,
            PointerValue = (IntPtr)(&guidValue),
        };

        int result = storage.WriteMultiple(1, (IntPtr)(&spec), (IntPtr)(&value), 2);
        return result >= 0;
    }
}

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=035ADE
// Hairs-Human:        PENDING
internal static class WindowsScannerFaults
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=83B721
    // Hairs-Human:        PENDING
    public static InputScannerException CreateException(int hresult, string message, string nativeFacility = "WIA")
    {
        (InputFault fault, ScannerFaultCode faultCode) = CreateFault(hresult, message, nativeFacility);
        return new InputScannerException(fault, faultCode);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=6A7F1A
    // Hairs-Human:        PENDING
    public static (InputFault Fault, ScannerFaultCode FaultCode) CreateFault(int hresult, string message, string nativeFacility = "WIA")
    {
        (InputErrorCategory category, ScannerFaultCode faultCode) = hresult switch
        {
            ComNative.E_ACCESSDENIED => (InputErrorCategory.PermissionDenied, ScannerFaultCode.None),
            ComNative.E_NOTFOUND or
                WindowsWiaConstants.WIA_S_NO_DEVICE_AVAILABLE => (InputErrorCategory.DeviceNotFound, ScannerFaultCode.None),
            WindowsWiaConstants.WIA_ERROR_BUSY or
                WindowsWiaConstants.WIA_ERROR_DEVICE_LOCKED or
                WindowsWiaConstants.WIA_ERROR_WARMING_UP => (InputErrorCategory.DeviceBusy, ScannerFaultCode.None),
            WindowsWiaConstants.WIA_ERROR_OFFLINE or
                WindowsWiaConstants.WIA_ERROR_ITEM_DELETED or
                WindowsWiaConstants.WIA_ERROR_DEVICE_COMMUNICATION => (InputErrorCategory.DeviceRemoved, ScannerFaultCode.None),
            WindowsWiaConstants.WIA_ERROR_INVALID_COMMAND or
                WindowsWiaConstants.WIA_ERROR_INCORRECT_HARDWARE_SETTING => (InputErrorCategory.UnsupportedCapability, ScannerFaultCode.None),
            WindowsWiaConstants.WIA_ERROR_PAPER_JAM or
                WindowsWiaConstants.WIA_ERROR_PAPER_PROBLEM => (InputErrorCategory.CaptureDiscontinuity, ScannerFaultCode.PaperJam),
            WindowsWiaConstants.WIA_ERROR_PAPER_EMPTY => (InputErrorCategory.CaptureDiscontinuity, ScannerFaultCode.FeederEmpty),
            WindowsWiaConstants.WIA_ERROR_COVER_OPEN => (InputErrorCategory.CaptureDiscontinuity, ScannerFaultCode.CoverOpen),
            WindowsWiaConstants.WIA_ERROR_LAMP_OFF => (InputErrorCategory.NativeFailure, ScannerFaultCode.LampFailure),
            WindowsWiaConstants.WIA_ERROR_MULTI_FEED => (InputErrorCategory.CaptureDiscontinuity, ScannerFaultCode.MultiFeedDetected),
            WindowsWiaConstants.REGDB_E_CLASSNOTREG => (InputErrorCategory.HostUnavailable, ScannerFaultCode.None),
            _ => (InputErrorCategory.NativeFailure, ScannerFaultCode.None),
        };

        InputFault fault = new(category, FormatNativeFailureMessage(message, hresult, nativeFacility),
            nativeErrorCode: hresult, nativeFacility: nativeFacility);
        return (fault, faultCode);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=A215D7
    // Hairs-Human:        PENDING
    public static void ThrowIfFailed(int hresult, string message, string nativeFacility = "WIA")
    {
        if (hresult < 0)
            throw CreateException(hresult, message, nativeFacility);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=5198B7
    // Hairs-Human:        PENDING
    private static string FormatNativeFailureMessage(string message, int hresult, string nativeFacility)
    {
        string formattedCode = "0x" + unchecked((uint)hresult).ToString("X8");
        string? name = GetNativeErrorName(hresult);
        string suffix = name is null
            ? nativeFacility + " HRESULT " + formattedCode
            : nativeFacility + " HRESULT " + formattedCode + " (" + name + ")";

        return message + " Native error: " + suffix + ".";
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=405333
    // Hairs-Human:        PENDING
    private static string? GetNativeErrorName(int hresult) => hresult switch
    {
        ComNative.E_ACCESSDENIED => "E_ACCESSDENIED",
        ComNative.E_NOTFOUND => "E_NOTFOUND",
        ComNative.E_NOINTERFACE => "E_NOINTERFACE",
        ComNative.RPC_E_CHANGED_MODE => "RPC_E_CHANGED_MODE",
        WindowsWiaConstants.REGDB_E_CLASSNOTREG => "REGDB_E_CLASSNOTREG",
        WindowsWiaConstants.WIA_ERROR_GENERAL_ERROR => "WIA_ERROR_GENERAL_ERROR",
        WindowsWiaConstants.WIA_ERROR_PAPER_JAM => "WIA_ERROR_PAPER_JAM",
        WindowsWiaConstants.WIA_ERROR_PAPER_EMPTY => "WIA_ERROR_PAPER_EMPTY",
        WindowsWiaConstants.WIA_ERROR_PAPER_PROBLEM => "WIA_ERROR_PAPER_PROBLEM",
        WindowsWiaConstants.WIA_ERROR_OFFLINE => "WIA_ERROR_OFFLINE",
        WindowsWiaConstants.WIA_ERROR_BUSY => "WIA_ERROR_BUSY",
        WindowsWiaConstants.WIA_ERROR_WARMING_UP => "WIA_ERROR_WARMING_UP",
        WindowsWiaConstants.WIA_ERROR_USER_INTERVENTION => "WIA_ERROR_USER_INTERVENTION",
        WindowsWiaConstants.WIA_ERROR_ITEM_DELETED => "WIA_ERROR_ITEM_DELETED",
        WindowsWiaConstants.WIA_ERROR_DEVICE_COMMUNICATION => "WIA_ERROR_DEVICE_COMMUNICATION",
        WindowsWiaConstants.WIA_ERROR_INVALID_COMMAND => "WIA_ERROR_INVALID_COMMAND",
        WindowsWiaConstants.WIA_ERROR_INCORRECT_HARDWARE_SETTING => "WIA_ERROR_INCORRECT_HARDWARE_SETTING",
        WindowsWiaConstants.WIA_ERROR_DEVICE_LOCKED => "WIA_ERROR_DEVICE_LOCKED",
        WindowsWiaConstants.WIA_ERROR_EXCEPTION_IN_DRIVER => "WIA_ERROR_EXCEPTION_IN_DRIVER",
        WindowsWiaConstants.WIA_ERROR_INVALID_DRIVER_RESPONSE => "WIA_ERROR_INVALID_DRIVER_RESPONSE",
        WindowsWiaConstants.WIA_ERROR_COVER_OPEN => "WIA_ERROR_COVER_OPEN",
        WindowsWiaConstants.WIA_ERROR_LAMP_OFF => "WIA_ERROR_LAMP_OFF",
        WindowsWiaConstants.WIA_ERROR_MULTI_FEED => "WIA_ERROR_MULTI_FEED",
        WindowsWiaConstants.WIA_S_NO_DEVICE_AVAILABLE => "WIA_S_NO_DEVICE_AVAILABLE",
        _ => null,
    };
}
