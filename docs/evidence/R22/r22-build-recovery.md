### Windows x64 build verification
- EditMode tests: 3 passed.
- Extracted the release ZIP into a fresh folder and launched ExplorerBeacon.exe.
- Verified that the Outpost scene loaded and the player could move.
## Recovery steps

1. Extract the full Windows x64 ZIP into a new folder.
2. Keep `ExplorerBeacon.exe`, `ExplorerBeacon_Data`, and the DLLs together.
3. Launch `ExplorerBeacon.exe` and verify that Outpost loads and the player can move.

## Rebuild the Windows x64 release

1. Clone the repository and check out the source tag for the version to reproduce. For v0.1.1, use `v0.1.1`.
2. Open the `ExplorerBeacon` folder in Unity Hub. Use the Unity Editor version listed in `ExplorerBeacon/ProjectSettings/ProjectVersion.txt`.
3. Run all EditMode tests in Unity Test Runner. Continue only if all three pass.
4. Open Build Profiles, select Windows x64, and confirm that the Outpost scene is included in the build. Build into a new, empty folder.
5. ZIP the entire build output, including `ExplorerBeacon.exe`, `ExplorerBeacon_Data`, and the DLLs. Use the naming pattern `ExplorerBeacon-v<version>-Windows-x64.zip`. For v0.1.1, the file is `ExplorerBeacon-v0.1.1-Windows-x64.zip`.
6. Extract the ZIP into a different folder and run `ExplorerBeacon.exe`. Verify that Outpost loads and the player can move before attaching the ZIP to the matching GitHub Release.

## Roll back to a previous release

If a new release fails, download the previous working Windows ZIP from [GitHub Releases](https://github.com/anguyen0344/CS110_FINAL/releases). Extract it into a separate folder and launch `ExplorerBeacon.exe`. If you need to rebuild the older version, check out its source tag and follow the rebuild steps above.

## Evidence

- [EditMode test results](./r22-editmode-tests.png)
- [Windows build running](./r22-windows-build.png)
- [Successful Windows x64 rebuild from v0.1.1 source](./r22-rebuild-success.png)