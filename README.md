# YMC Institute All-in-One Driver Solution

A Windows desktop utility with a dark navy and yellow driver-list interface, branded **Developed by YMCInstitute**.

## Download

[Download the Windows x64 ZIP](https://github.com/yachikamobile-bot/YMCInstituteMobileDriverTool/raw/refs/heads/main/downloads/YMCInstituteDriverToolkit-win-x64.zip), then extract it and run `YMCInstituteDriverTool.exe`.

SHA-256: `2dd8a866a26bbdc69a12f1b08498769f1b08046fd496e01d182f8c521c64c460`

The executable is not code-signed. Review the source before running it; Windows may show security or administrator prompts.

## Supported automatic installs

- Google Android USB driver. Windows `pnputil` validates the driver package when adding it to the driver store.
- Google Android platform-tools, extracted under `%LOCALAPPDATA%\YMCInstitute\MobileDriverTool`.
- Microsoft Visual C++ runtimes for x64 and x86. The app checks each Microsoft Authenticode signature before launching the installer.

Use **Install All** for the supported one-click sequence. The tool asks before starting and Windows may request administrator permission.

## Driver list

Samsung, Huawei, OPPO, vivo, USB Dk, and libusb-win32 entries open their vendor or upstream project page. SPD/Spreadtrum packages are not installed because a universal official package could not be verified. For those drivers, use the phone manufacturer's exact-model support page; avoid repackaged driver bundles. **Open Folder** opens the local download/extraction directory.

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
