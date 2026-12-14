using System.Drawing;

namespace YMCInstituteDriverTool;

internal enum PackageAction
{
    PlatformTools,
    GoogleUsbDriver,
    MicrosoftRuntimeBundle,
    UpstreamMsiInstaller,
    ManualOnly
}

internal sealed record DriverPackage(
    string Name,
    string Detail,
    string IconText,
    Color IconColor,
    PackageAction Action,
    IReadOnlyList<Uri>? DownloadUrls = null);

internal static class DriverCatalog
{
    public static readonly IReadOnlyList<DriverPackage> Packages =
    [
        new(
            "Vivo USB Driver",
            "Direct verified installer unavailable • no website will be opened",
            "V",
            Color.FromArgb(36, 119, 238),
            PackageAction.ManualOnly),
        new(
            "Samsung Android USB Driver",
            "Direct verified installer unavailable • no website will be opened",
            "S",
            Color.FromArgb(45, 122, 240),
            PackageAction.ManualOnly),
        new(
            "OPPO MTK / Qualcomm USB Driver",
            "Model-specific direct installer not verified • no website will be opened",
            "O",
            Color.FromArgb(33, 190, 135),
            PackageAction.ManualOnly),
        new(
            "libusb-win32",
            "No verified signed direct installer configured • no website will be opened",
            "USB",
            Color.FromArgb(224, 158, 47),
            PackageAction.ManualOnly),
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
            [new Uri("https://dl.google.com/android/repository/usb_driver_r13-windows.zip")]),
        new(
            "Minimal ADB Fastboot",
            "Google platform-tools alternative • official ADB and Fastboot",
            "FB",
            Color.FromArgb(233, 78, 89),
            PackageAction.PlatformTools,
            [new Uri("https://dl.google.com/android/repository/platform-tools-latest-windows.zip")]),
        new(
            "USB DK",
            "Upstream release • downloads in-app and checks Authenticode before install",
            "DK",
            Color.FromArgb(34, 183, 212),
            PackageAction.UpstreamMsiInstaller,
            [new Uri("https://github.com/daynix/UsbDk/releases/download/v1.00-22/UsbDk_1.0.22_x64.msi")]),
        new(
            "Huawei USB Driver",
            "Direct verified installer unavailable • no website will be opened",
            "H",
            Color.FromArgb(240, 76, 80),
            PackageAction.ManualOnly),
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
            or PackageAction.UpstreamMsiInstaller
            or PackageAction.MicrosoftRuntimeBundle).ToArray();

    public static bool IsTrustedHost(Uri uri)
    {
        if (uri.Scheme != Uri.UriSchemeHttps)
        {
            return false;
        }

        return uri.Host switch
        {
            "dl.google.com" =>
                uri.AbsolutePath is "/android/repository/platform-tools-latest-windows.zip"
                    or "/android/repository/usb_driver_r13-windows.zip",
            "aka.ms" =>
                uri.AbsolutePath is "/vs/17/release/vc_redist.x64.exe"
                    or "/vs/17/release/vc_redist.x86.exe",
            "github.com" =>
                uri.AbsolutePath == "/daynix/UsbDk/releases/download/v1.00-22/UsbDk_1.0.22_x64.msi",
            _ => false
        };
    }

    public static bool IsApprovedRedirectHost(Uri uri) =>
        uri.Scheme == Uri.UriSchemeHttps &&
        uri.Host is "dl.google.com"
            or "aka.ms"
            or "download.visualstudio.microsoft.com"
            or "download.microsoft.com"
            or "github.com"
            or "release-assets.githubusercontent.com";
}
