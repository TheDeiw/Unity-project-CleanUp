# Contributing

Thanks for helping out!

## Reporting a bug

Open an issue with:

- what you did and what happened,
- your Windows version and the Unity version of the affected project,
- the status line text, if there was an error.

## Pull requests

1. Fork the repo and create a branch from `main`.
2. Keep the change focused. One fix or feature per PR.
3. Run `dotnet test` and make sure it passes. Add a test in `tests/UnityCleanUp.Tests` for new logic in `ProjectScanner` or `Cleaner`.
4. Describe what changed and why in the PR.

## Ground rules for the code

- This tool deletes files. Anything that changes **what** gets deleted needs a test that proves `Assets`, `Packages` and `ProjectSettings` survive.
- Long work runs off the UI thread and reports progress. The window must never freeze.
- No new NuGet dependencies without a good reason.
