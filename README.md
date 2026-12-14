# YMC Institute All-in-One Driver Solution

A Windows desktop utility with a dark navy and yellow driver-list interface, branded **Developed by YMCInstitute**.

## Download

[Download the Windows x64 ZIP](https://github.com/yachikamobile-bot/YMCInstituteMobileDriverTool/raw/refs/heads/main/downloads/YMCInstituteDriverToolkit-win-x64.zip), then extract it and run `YMCInstituteDriverTool.exe`.

SHA-256: `d6f041f4516cf373e6eb63f2762118f21b89df613d1cb918467fa01f07f40c97`

The executable is not code-signed. Review the source before running it; Windows may show security or administrator prompts.

## Supported automatic installs

- Google Android USB driver. Windows `pnputil` validates the driver package when adding it to the driver store.
- Google Android platform-tools, extracted under `%LOCALAPPDATA%\YMCInstitute\MobileDriverTool`.
- USB Dk from its upstream GitHub release. The app verifies the Authenticode signature before running the MSI installer.
- Microsoft Visual C++ runtimes for x64 and x86. The app checks each Microsoft Authenticode signature before launching the installer.

Use **Install All** for the supported one-click sequence. Downloads happen inside the app; it does not open a browser. The tool asks before starting and Windows may request administrator permission.

## Driver list

Rows without a verified direct installer (Samsung, Huawei, OPPO, vivo, libusb-win32, and SPD/Spreadtrum) are disabled; the app will not redirect to a website or fetch an unverified bundle. **Open Folder** opens the local download/extraction directory.

The official Google platform-tools provide ADB and Fastboot as a safer alternative to redistributing Minimal ADB and Fastboot. Vendor packages are not bundled or fetched from unofficial mirrors.

## Build

Requires the .NET 8 SDK and Windows. From this directory, run:

```powershell
dotnet build -c Release
```

The Windows app targets `net8.0-windows` and uses Windows Forms.

To publish a standalone x64 executable:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

The executable is written to `bin/Release/net8.0-windows/win-x64/publish/YMCInstituteDriverTool.exe`.
