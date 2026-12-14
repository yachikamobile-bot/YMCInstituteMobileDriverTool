# YMC Institute Mobile Driver Toolkit

A Windows desktop utility for Android USB drivers, ADB/Fastboot tools, and Microsoft Visual C++ runtimes.

## Download

[Download the Windows x64 ZIP](https://github.com/yachikamobile-bot/YMCInstituteMobileDriverTool/raw/refs/heads/main/downloads/YMCInstituteDriverToolkit-win-x64.zip), then extract it and run `YMCInstituteDriverTool.exe`.

SHA-256: `abfba183f9ef8528b4b83f1bd06d95b9f57ceb3770aa11b1866094b109df962d`

The executable is not code-signed. Review the source before running it; Windows may show security or administrator prompts.

## What it can install automatically

- Google Android USB driver. Windows `pnputil` validates the driver package when adding it to the driver store.
- Google Android platform-tools, extracted under `%LOCALAPPDATA%\YMCInstitute\MobileDriverTool`.
- Microsoft Visual C++ runtimes for x64 and x86. The app checks the Microsoft Authenticode signature before launching either installer.

Use **Install supported essentials** for the supported one-click sequence. The tool asks before starting and Windows may request administrator permission.

## Other requested packages

Samsung, Huawei, OPPO, vivo, USB Dk, and libusb-win32 entries open their vendor or upstream project page. SPD/Spreadtrum packages are not installed because a universal official package could not be verified. For those drivers, use the phone manufacturer's exact-model support page; avoid repackaged driver bundles.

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
