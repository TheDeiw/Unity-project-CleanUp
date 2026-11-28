# Unity Project CleanUp

Free up gigabytes of disk space taken by Unity project caches. Point it at the folder with your projects, see how much each one takes, and clean them with one click.

![Unity Project CleanUp](docs/screenshot.png)

## Why

Every Unity project keeps a `Library` folder that Unity can rebuild from your `Assets`, `Packages` and `ProjectSettings`. It grows quietly: `Library\Bee`, the build cache, alone often reaches 5–10 GB on projects you have built a few times. Old projects you are not working on keep all of it.

## Features

- **Finds projects in subfolders.** Pick a folder and press **Analyze**. Projects nested in group folders are found too. The search never goes inside a project or follows symlinks, so it takes a few seconds.
- **Shows where the space goes.** For each project: total size, a bar showing how much of it is cache, and the build cache and total cache sizes. Click a column header to sort.
- **Two clean levels per project.** Hover a button to see what it deletes, or press **?** for a short guide:

  | Action | Deletes | Effect |
  | --- | --- | --- |
  | **Light clean** | Build cache: `Library\Bee` | Compiled scripts and build artifacts. The project opens without a reimport; the next build is slower. It grows with every build, so on built projects it is usually the biggest part of `Library`. |
  | **Full clean** | All cache: `Library`, `Temp`, `obj`, `Logs` | Everything Unity can regenerate. Frees the most; Unity reimports the project on next open, which can take from minutes to an hour. |

- **Clean several projects at once.** Tick the checkboxes (or the header checkbox for all) and use **Light clean selected** / **Full clean selected**.
- **Never freezes.** Scanning, measuring and deleting run in the background with a progress bar and a **Cancel** button.
- **Safe by default.**
  - Projects open in the Unity Editor are detected and skipped.
  - Every delete asks for confirmation.
  - Only the folders listed above are deleted. `Assets`, `Packages`, `ProjectSettings` and `UserSettings` are never touched.
- **Dark Windows 11 look** using the built-in WPF Fluent theme.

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

## Command-line alternative

[`scripts/Clean-UnityProjects.ps1`](scripts/Clean-UnityProjects.ps1) does the same from PowerShell 7. It is a dry run unless you pass `-Delete`:

```powershell
./scripts/Clean-UnityProjects.ps1 -Root 'D:\Unity Projects'                    # show what would be freed
./scripts/Clean-UnityProjects.ps1 -Root 'D:\Unity Projects' -BeeOnly -Delete   # light clean everything
./scripts/Clean-UnityProjects.ps1 -Root 'D:\Unity Projects' -Delete            # full clean everything
```

## Project layout

```
src/UnityCleanUp/
  ProjectScanner.cs   finds projects, measures sizes, detects projects open in Unity
  Cleaner.cs          deletes cache folders file by file with progress
  ProjectItem.cs      one row of the list
  MainWindow.xaml(.cs) the UI
  ConfirmDialog.cs    dark-themed confirmation dialog
tests/UnityCleanUp.Tests/  xUnit tests on throwaway fake projects
scripts/              PowerShell version
```

## Contributing

Issues and pull requests are welcome, see [CONTRIBUTING.md](CONTRIBUTING.md).

## License

[MIT](LICENSE)
