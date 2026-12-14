using System.Drawing;

namespace YMCInstituteDriverTool;

internal enum PackageAction
{
    PlatformTools,
    GoogleUsbDriver,
    MicrosoftRuntimeBundle,
    VendorPage,
    ManualOnly
}

internal sealed record DriverPackage(
    string Name,
    string Detail,
    string IconText,
    Color IconColor,
    PackageAction Action,
    IReadOnlyList<Uri>? DownloadUrls = null,
    Uri? SupportUrl = null);

internal static class DriverCatalog
{
    public static readonly IReadOnlyList<DriverPackage> Packages =
    [
        new(
            "Vivo USB Driver",
            "vivo USB driver • official support page",
            "V",
            Color.FromArgb(36, 119, 238),
            PackageAction.VendorPage,
            SupportUrl: new Uri("https://www.vivo.com/en/support")),
        new(
            "Samsung Android USB Driver",
            "Samsung Android USB driver • official download page",
            "S",
            Color.FromArgb(45, 122, 240),
            PackageAction.VendorPage,
            SupportUrl: new Uri("https://developer.samsung.com/android-usb-driver")),
        new(
            "OPPO MTK / Qualcomm USB Driver",
            "Model-specific OPPO USB package • official support page",
            "O",
            Color.FromArgb(33, 190, 135),
            PackageAction.VendorPage,
            SupportUrl: new Uri("https://support.oppo.com/")),
        new(
            "libusb-win32",
            "Upstream project • review package and signing before install",
            "USB",
            Color.FromArgb(224, 158, 47),
            PackageAction.VendorPage,
            SupportUrl: new Uri("https://sourceforge.net/projects/libusb-win32/")),
        new(
            "SPD Spreadtrum Driver 77xx",
            "No universal official package verified • exact model required",
            "SPD",
            Color.FromArgb(145, 92, 238),
            PackageAction.ManualOnly),
        new(
            "ADB Driver",
            "Google Android USB driver • signed package checked by Windows",
            "ADB",
            Color.FromArgb(38, 190, 109),
            PackageAction.GoogleUsbDriver,
            [new Uri("https://dl.google.com/android/repository/usb_driver_r13-windows.zip")],
            new Uri("https://developer.android.com/studio/run/win-usb")),
        new(
            "Minimal ADB Fastboot",
            "Google platform-tools alternative • official ADB and Fastboot",
            "FB",
            Color.FromArgb(233, 78, 89),
            PackageAction.PlatformTools,
            [new Uri("https://dl.google.com/android/repository/platform-tools-latest-windows.zip")]),
        new(
            "USB DK",
            "Upstream releases • review release and package signing",
            "DK",
            Color.FromArgb(34, 183, 212),
            PackageAction.VendorPage,
            SupportUrl: new Uri("https://github.com/daynix/UsbDk/releases")),
        new(
            "Huawei USB Driver",
            "Huawei USB software • official support page",
            "H",
            Color.FromArgb(240, 76, 80),
            PackageAction.VendorPage,
            SupportUrl: new Uri("https://consumer.huawei.com/en/support/")),
        new(
            "Visual C++ Runtimes All-in-One",
            "Microsoft Visual C++ runtimes • x64 and x86",
            "C++",
            Color.FromArgb(50, 127, 235),
            PackageAction.MicrosoftRuntimeBundle,
            [
                new Uri("https://aka.ms/vs/17/release/vc_redist.x64.exe"),
                new Uri("https://aka.ms/vs/17/release/vc_redist.x86.exe")
            ])
    ];

    public static IReadOnlyList<DriverPackage> SupportedEssentials =>
        Packages.Where(package => package.Action is PackageAction.PlatformTools
            or PackageAction.GoogleUsbDriver
            or PackageAction.MicrosoftRuntimeBundle).ToArray();

    public static bool IsTrustedHost(Uri uri) =>
        uri.Scheme == Uri.UriSchemeHttps &&
        uri.Host is "dl.google.com" or "aka.ms";

    public static bool IsApprovedRedirectHost(Uri uri) =>
        uri.Scheme == Uri.UriSchemeHttps &&
        uri.Host is "dl.google.com" or "aka.ms" or "download.visualstudio.microsoft.com" or "download.microsoft.com";
}
