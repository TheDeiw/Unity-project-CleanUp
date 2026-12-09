<p align="center">
  <img src="assets/icon.svg" width="112" alt="">
</p>

<h1 align="center">Unity Project CleanUp</h1>

<p align="center">
  Free up gigabytes of disk space taken by Unity project caches.<br>
  Point it at the folder with your projects, see how much each one takes, and clean them with one click.
</p>

<p align="center">
  <a href="../../releases/latest"><img src="https://img.shields.io/github/v/release/TheDeiw/Unity-project-CleanUp?label=release" alt="Latest release"></a>
  <a href="../../releases"><img src="https://img.shields.io/github/downloads/TheDeiw/Unity-project-CleanUp/total" alt="Downloads"></a>
  <a href="../../actions/workflows/build.yml"><img src="https://github.com/TheDeiw/Unity-project-CleanUp/actions/workflows/build.yml/badge.svg" alt="Build"></a>
  <img src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078D6" alt="Windows 10 | 11">
  <img src="https://img.shields.io/badge/.NET-11-512BD4" alt=".NET 11">
  <a href="LICENSE"><img src="https://img.shields.io/github/license/TheDeiw/Unity-project-CleanUp" alt="License: MIT"></a>
</p>

<p align="center">
  <a href="https://thedeiw.github.io/Unity-project-CleanUp/"><b>Website</b></a> ·
  <a href="https://apps.microsoft.com/detail/9N7KZGFZSSPW"><b>Microsoft Store</b></a> ·
  <a href="../../releases/latest"><b>Download UnityCleanUp.exe</b></a>
</p>

![Unity Project CleanUp](docs/screenshot.png)

![Global caches page with individual Asset Store packages](docs/screenshot-caches.png)

| Every delete asks first | Light theme |
| --- | --- |
| ![Confirmation before a full clean of two projects](docs/screenshot-confirm.png) | ![The projects list in the light theme](docs/screenshot-light.png) |

## Why

Every Unity project keeps a `Library` folder that Unity can rebuild from your `Assets`, `Packages` and `ProjectSettings`. It grows quietly: `Library\Bee`, the build cache, alone often reaches 5–10 GB on projects you have built a few times. Old projects you are not working on keep all of it.

## Features

- **Finds projects in subfolders.** Pick a folder and press **Analyze**. Projects nested in group folders are found too. The search never goes inside a project or follows symlinks, so it takes a few seconds, and the status line shows how long it took. The last folder is remembered.
- **Shows where the space goes.** For each project: total size, a bar showing how much of it is cache, and the build cache and total cache sizes. Click a column header to sort.
- **Two clean levels per project.** Hover a button to see what it deletes, or open **How it works** in the side menu for a short guide:

  | Action | Deletes | Effect |
  | --- | --- | --- |
  | **Light clean** | Build cache: `Library\Bee` | Compiled scripts and build artifacts. The project opens without a reimport; the next build is slower. It grows with every build, so on built projects it is usually the biggest part of `Library`. |
  | **Full clean** | All cache: `Library`, `Temp`, `obj`, `Logs` | Everything Unity can regenerate. Frees the most; Unity reimports the project on next open, which can take from minutes to an hour. |

- **Clean several projects at once.** Tick the checkboxes (or the header checkbox for all) and use **Light clean selected** / **Full clean selected**.
- **Global caches.** A second page shows Unity's shared Asset Store downloads, package cache and lighting (GI) cache, and cleans each one. Asset Store packages are listed one by one and can be deleted individually or shown in File Explorer. Caches are measured once; press **Rescan** to measure them again. Projects and caches can be opened in File Explorer.
- **Never freezes.** Scanning, measuring and deleting run in the background with a progress bar. While something runs, **Analyze** (or **Rescan**) turns into **Cancel**.
- **Safe by default.**
  - Projects open in the Unity Editor are detected and skipped.
  - Every delete asks for confirmation.
  - In projects only the folders listed above are deleted; on the Global caches page only Unity's three shared caches (or a single Asset Store package). `Assets`, `Packages`, `ProjectSettings` and `UserSettings` are never touched.
- **11 languages**: English, Ukrainian, Chinese (Simplified), Hindi, Spanish, French, Arabic, Portuguese, Japanese, German and Korean. Follows the Windows language and can be switched in the side menu without restarting; Arabic uses a right-to-left layout.
- **Light and dark themes**, or follow Windows. Windows 11 look using the built-in WPF Fluent theme, with a collapsible side menu and smooth scrolling.

## Download

Get `UnityCleanUp.exe` from the [latest release](../../releases/latest). It is a single self-contained file, no installation or .NET runtime needed. Windows 10/11 x64.

> Windows SmartScreen may warn about an unsigned app the first time. Choose **More info → Run anyway**, or build it yourself from source.

## What you lose after a full clean

Your scenes, assets, packages and project settings stay. Unity regenerates the rest, but a few local things live only in `Library` and reset:

- **the active build platform** (stored in `Library\EditorUserBuildSettings.asset`). An Android or iOS project may reopen on the default platform; open it from Unity Hub with the right platform selected to avoid a second reimport,
- the scene that was open last,
- local caches such as compiled shaders and the Addressables build cache (rebuilt on demand).

When in doubt, use **Light clean**: it frees most of the space on projects you have built and costs only a longer next build.

## Build from source

Requires the [.NET 11 SDK](https://dotnet.microsoft.com/download) on Windows.

```powershell
git clone https://github.com/TheDeiw/Unity-project-CleanUp.git
cd Unity-project-CleanUp
dotnet run --project src/UnityCleanUp
```

Run the tests:

```powershell
dotnet test
```

Build the single-file `UnityCleanUp.exe` into `publish/`:

```powershell
dotnet publish src/UnityCleanUp -c Release -r win-x64 -o publish
```

## Microsoft Store package

[`scripts/Pack-Msix.ps1`](scripts/Pack-Msix.ps1) builds an unsigned `publish/UnityCleanUp-<version>.msix` for upload to Partner Center (the Store signs it). It needs the Windows 10/11 SDK. The script's defaults are this app's Store identity:

```powershell
./scripts/Pack-Msix.ps1 -Version 1.1.0
```

Publishing your own fork? Pass `-IdentityName`, `-Publisher` and `-PublisherDisplayName` from **Partner Center → your app → Product identity**.

The icon lives in [`assets/icon.svg`](assets/icon.svg). After editing it, regenerate `assets/icon.ico` and the package images with `pwsh -STA -File scripts/Render-Icon.ps1`.

## Project layout

```
src/UnityCleanUp/
  ProjectScanner.cs   finds projects, measures sizes, detects projects open in Unity
  Cleaner.cs          deletes cache folders file by file with progress
  ProjectItem.cs      one row of the list
  GlobalCache.cs      shared Unity caches and Asset Store packages
  L.cs, Strings*.resx localization (switches live)
  Settings.cs         saved language, theme and last folder; theme switching
  SmoothScroll.cs     animated mouse-wheel scrolling
  MainWindow.xaml(.cs) the UI
  ConfirmDialog.cs    themed confirmation dialog
tests/UnityCleanUp.Tests/  xUnit tests on throwaway fake projects
assets/               icon source (SVG) and the app .ico
packaging/            MSIX manifest template, Store images and listing texts
scripts/              icon renderer, MSIX packer
```

## Contributing

Issues and pull requests are welcome, see [CONTRIBUTING.md](CONTRIBUTING.md).

## Privacy

The app collects no data and makes no network connections. See [PRIVACY.md](PRIVACY.md).

## License

[MIT](LICENSE)
