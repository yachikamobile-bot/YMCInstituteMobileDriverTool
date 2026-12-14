namespace YMCInstituteDriverTool;

internal enum PackageAction
{
    PlatformTools,
    GoogleUsbDriver,
    MicrosoftRuntime,
    VendorPage,
    ManualOnly
}

internal sealed record DriverPackage(
    string Name,
    string Description,
    PackageAction Action,
    Uri? DownloadUrl = null,
    Uri? SupportUrl = null,
    string? Note = null);

internal static class DriverCatalog
{
    public static readonly IReadOnlyList<DriverPackage> Packages =
    [
        new(
            "ADB & Fastboot (official platform-tools)",
            "Google's official alternative to Minimal ADB and Fastboot. Downloads and extracts the tools.",
            PackageAction.PlatformTools,
            new Uri("https://dl.google.com/android/repository/platform-tools-latest-windows.zip")),
        new(
            "Google Android USB Driver",
            "Downloads Google's USB driver and asks Windows to add its signed driver package.",
            PackageAction.GoogleUsbDriver,
            new Uri("https://dl.google.com/android/repository/usb_driver_r13-windows.zip"),
            new Uri("https://developer.android.com/studio/run/win-usb")),
        new(
            "Microsoft Visual C++ Runtime (x64)",
            "Downloads and installs Microsoft's current x64 runtime after checking its digital signature.",
            PackageAction.MicrosoftRuntime,
            new Uri("https://aka.ms/vs/17/release/vc_redist.x64.exe")),
        new(
            "Microsoft Visual C++ Runtime (x86)",
            "Downloads and installs Microsoft's current x86 runtime after checking its digital signature.",
            PackageAction.MicrosoftRuntime,
            new Uri("https://aka.ms/vs/17/release/vc_redist.x86.exe")),
        new(
            "Samsung Android USB Driver",
            "Open Samsung's Android USB driver page.",
            PackageAction.VendorPage,
            SupportUrl: new Uri("https://developer.samsung.com/android-usb-driver")),
        new(
            "Huawei USB Driver",
            "Open Huawei support to find the driver for your exact phone model and region.",
            PackageAction.VendorPage,
            SupportUrl: new Uri("https://consumer.huawei.com/en/support/")),
        new(
            "OPPO USB Driver (MTK / Qualcomm)",
            "Use the official OPPO support page. A compatible package depends on the exact model.",
            PackageAction.VendorPage,
            SupportUrl: new Uri("https://support.oppo.com/")),
        new(
            "vivo USB Driver",
            "Open vivo support to find model-specific software.",
            PackageAction.VendorPage,
            SupportUrl: new Uri("https://www.vivo.com/en/support")),
        new(
            "USB Dk",
            "Upstream project and release information. Review the release and its signing before installing.",
            PackageAction.VendorPage,
            SupportUrl: new Uri("https://github.com/daynix/UsbDk/releases")),
        new(
            "libusb-win32",
            "Upstream project files; this tool does not install third-party driver packages automatically.",
            PackageAction.VendorPage,
            SupportUrl: new Uri("https://sourceforge.net/projects/libusb-win32/")),
        new(
            "SPD / Spreadtrum 77xx",
            "No universal official download was verified. Obtain a package from the phone manufacturer for the exact model.",
            PackageAction.ManualOnly),
        new(
            "OPPO MTK / Qualcomm packages",
            "No universal official download was verified. Use the OPPO support page and exact-model documentation.",
            PackageAction.ManualOnly,
            SupportUrl: new Uri("https://support.oppo.com/"))
    ];

    public static IReadOnlyList<DriverPackage> SupportedEssentials =>
        Packages.Where(package => package.Action is PackageAction.PlatformTools
            or PackageAction.GoogleUsbDriver
            or PackageAction.MicrosoftRuntime).ToArray();

    public static bool IsTrustedHost(Uri uri) =>
        uri.Scheme == Uri.UriSchemeHttps &&
        uri.Host is "dl.google.com" or "aka.ms";

    public static bool IsApprovedRedirectHost(Uri uri) =>
        uri.Scheme == Uri.UriSchemeHttps &&
        uri.Host is "dl.google.com" or "aka.ms" or "download.visualstudio.microsoft.com" or "download.microsoft.com";
}
