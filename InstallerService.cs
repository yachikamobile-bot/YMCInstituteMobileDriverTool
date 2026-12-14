using System.Diagnostics;
using System.IO.Compression;
using System.Net.Http;
using System.Text;

namespace YMCInstituteDriverTool;

internal sealed class InstallerService
{
    private static readonly HttpClient Http = new()
    {
        Timeout = TimeSpan.FromMinutes(10)
    };

    private readonly string _workingDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "YMCInstitute",
        "MobileDriverTool");

    public async Task InstallAsync(DriverPackage package, Action<string> reportStatus)
    {
        if (package.DownloadUrls is not { Count: > 0 } ||
            package.DownloadUrls.Any(uri => !DriverCatalog.IsTrustedHost(uri)))
        {
            throw new InvalidOperationException("This package does not have an approved direct download source.");
        }

        Directory.CreateDirectory(_workingDirectory);

        switch (package.Action)
        {
            case PackageAction.PlatformTools:
            {
                var archive = await DownloadAsync(package.DownloadUrls[0], "platform-tools.zip", reportStatus);
                var destination = Path.Combine(_workingDirectory, $"platform-tools-{DateTime.UtcNow:yyyyMMddHHmmss}");
                Directory.CreateDirectory(destination);
                ZipFile.ExtractToDirectory(archive, destination);
                reportStatus($"Platform-tools extracted to: {Path.Combine(destination, "platform-tools")}");
                break;
            }
            case PackageAction.GoogleUsbDriver:
            {
                var archive = await DownloadAsync(package.DownloadUrls[0], "google-usb-driver.zip", reportStatus);
                var destination = Path.Combine(_workingDirectory, $"google-usb-driver-{DateTime.UtcNow:yyyyMMddHHmmss}");
                Directory.CreateDirectory(destination);
                ZipFile.ExtractToDirectory(archive, destination);
                var infPattern = Path.Combine(destination, "*.inf");
                reportStatus("Windows will verify the driver package before adding it.");
                await RunElevatedAsync(
                    Path.Combine(Environment.SystemDirectory, "pnputil.exe"),
                    $"/add-driver \"{infPattern}\" /subdirs /install");
                reportStatus("Google USB driver installation finished.");
                break;
            }
            case PackageAction.UpstreamMsiInstaller:
            {
                var installer = await DownloadAsync(
                    package.DownloadUrls[0],
                    Path.GetFileName(package.DownloadUrls[0].LocalPath),
                    reportStatus);
                reportStatus("Checking the USB Dk installer signature...");
                await VerifyAuthenticodeSignatureAsync(installer);
                reportStatus("Starting the verified USB Dk installer...");
                await RunElevatedAsync(
                    Path.Combine(Environment.SystemDirectory, "msiexec.exe"),
                    $"/i \"{installer}\" /passive /norestart");
                reportStatus("USB Dk installation finished.");
                break;
            }
            case PackageAction.MicrosoftRuntimeBundle:
            {
                foreach (var uri in package.DownloadUrls)
                {
                    var installer = await DownloadAsync(
                        uri,
                        Path.GetFileName(uri.LocalPath),
                        reportStatus);
                    reportStatus("Verifying Microsoft's digital signature...");
                    await VerifyAuthenticodeSignatureAsync(installer, "Microsoft Corporation");
                    reportStatus($"Installing Microsoft runtime ({Path.GetFileName(uri.LocalPath)})...");
                    await RunElevatedAsync(installer, "/install /quiet /norestart");
                }

                reportStatus("Microsoft Visual C++ runtimes installed.");
                break;
            }
            default:
                throw new InvalidOperationException("This package is not supported for automatic installation.");
        }
    }

    public void OpenWorkingFolder()
    {
        Directory.CreateDirectory(_workingDirectory);
        Process.Start(new ProcessStartInfo("explorer.exe", $"\"{_workingDirectory}\"") { UseShellExecute = true });
    }

    private async Task<string> DownloadAsync(Uri uri, string fileName, Action<string> reportStatus)
    {
        if (!DriverCatalog.IsTrustedHost(uri))
        {
            throw new InvalidOperationException("The download host is not approved.");
        }

        reportStatus($"Downloading from {uri.Host}...");
        using var response = await Http.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();
        if (response.RequestMessage?.RequestUri is not { } finalUri ||
            !DriverCatalog.IsApprovedRedirectHost(finalUri))
        {
            throw new InvalidOperationException("The download redirected to a host that is not approved.");
        }

        var path = Path.Combine(_workingDirectory, $"{Guid.NewGuid():N}-{fileName}");
        await using var target = File.Create(path);
        await using var source = await response.Content.ReadAsStreamAsync();
        await source.CopyToAsync(target);
        return path;
    }

    private static async Task VerifyAuthenticodeSignatureAsync(string path, string? requiredPublisher = null)
    {
        var escapedPath = path.Replace("'", "''", StringComparison.Ordinal);
        var publisherCheck = requiredPublisher is null
            ? string.Empty
            : $" -or $sig.SignerCertificate.Subject -notmatch '{requiredPublisher}'";
        var script = $"$sig = Get-AuthenticodeSignature -LiteralPath '{escapedPath}'; " +
                     $"if ($sig.Status -ne 'Valid'{publisherCheck}) {{ exit 1 }}";
        var encodedScript = Convert.ToBase64String(Encoding.Unicode.GetBytes(script));
        var startInfo = new ProcessStartInfo("powershell.exe")
        {
            UseShellExecute = false,
            CreateNoWindow = true
        };
        startInfo.ArgumentList.Add("-NoProfile");
        startInfo.ArgumentList.Add("-NonInteractive");
        startInfo.ArgumentList.Add("-EncodedCommand");
        startInfo.ArgumentList.Add(encodedScript);

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Could not start Windows PowerShell to verify the installer.");
        await process.WaitForExitAsync();
        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException("The Microsoft installer signature was missing or invalid; it was not run.");
        }
    }

    private static async Task RunElevatedAsync(string executable, string arguments)
    {
        var startInfo = new ProcessStartInfo(executable, arguments)
        {
            UseShellExecute = true,
            Verb = "runas"
        };

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException($"Could not start {Path.GetFileName(executable)}.");
        await process.WaitForExitAsync();
        if (process.ExitCode != 0 && process.ExitCode != 3010)
        {
            throw new InvalidOperationException(
                $"{Path.GetFileName(executable)} exited with code {process.ExitCode}.");
        }
    }
}
