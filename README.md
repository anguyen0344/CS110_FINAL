# Explorer Beacon — Restore the Outpost

**An Nguyen | CS110 Final Project | Unity 6 and C#**

Explorer Beacon is a short 3D exploration game. Your goal is to find the
missing Power Cell and bring it back to the Beacon to restore the outpost.
The game saves mission progress locally, and you can replay the mission
after completing it.

## Download and play

- [Project website](https://anguyen0344.github.io/CS110_FINAL/)
- [Windows x64 release — v0.1.1](https://github.com/anguyen0344/CS110_FINAL/releases/tag/v0.1.1)

1. On the release page, open **Assets** and download
   `ExplorerBeacon-v0.1.1-Windows-x64.zip`.
2. Extract the full ZIP to a new folder.
3. Open `ExplorerBeacon.exe` from the extracted folder.

## Grading Guide

The links below point to the evidence for each requirement. Start with
the Windows release to play the game, or open the evidence for a specific item.

| Requirement | What to look for | Evidence |
| --- | --- | --- |
| **R01** | Working Unity source and Windows build, authored mission logic, automated tests, and instructions for running the project. | [Unity project](ExplorerBeacon/) · [Windows release](https://github.com/anguyen0344/CS110_FINAL/releases/tag/v0.1.1) · [Game systems](#game-systems) · [Test results](docs/evidence/R10/r10-boundary-fixed.png) · [Run guide](#download-and-play) |
| **R02** | Save and restore progress: mission progress persists after closing and reopening the Windows build. An invalid completion flag is ignored, and the mission can still be completed normally. | [Test notes](docs/evidence/R02/r02-test-notes.md) · [Progress restored](docs/evidence/R02/r02-progress-restored.png) · [Invalid save on startup](docs/evidence/R02/r02-invalid-save-start.png) · [Mission completed after recovery](docs/evidence/R02/r02-invalid-save-completed.png) |
| **R09** | Player movement, mission logic, and range checking have separate responsibilities. The replay feature was added to `BeaconInteraction.cs` without changing `PlayerMovement.cs`. | [Game systems](#game-systems) · [Module diagram and change example](docs/evidence/R14/r14-architecture-guide.md#r09--modular-architecture)
| **R10** | Three Unity EditMode regression tests cover distances below, exactly at, and above the interaction limit. The exact-limit test caught a boundary defect. After the fix, all three tests passed. | [Boundary test failure](docs/evidence/R10/r10-boundary-defect.png) · [All three tests passing after the fix](docs/evidence/R10/r10-boundary-fixed.png) |
| **R11** | Documents how the game handles saved mission data, including what happens when save keys are missing. | [Data handling report](docs/evidence/R11/r11-data-handling.md) · [Missing save keys screenshot](docs/evidence/R11/r11-missing-save-keys.png) |
| **R12** | Profiled the Windows build with Unity Profiler. Disabling shadows on the Power Cell cover showed no clear overall improvement, so shadows were restored. With shadows enabled, switching from 1080p to 720p reduced median frame time from 11.134 ms to 4.865 ms and the share of GPU frames over the 60 FPS frame budget from 3% to 1%. Verified that the rebuilt game launches at 720p by default. | [Profiling report](docs/evidence/R12/r12-performance.md) · [1080p capture](docs/evidence/R12/r12-1080p.png) · [720p capture](docs/evidence/R12/r12-720p.png) · [Default launch verification](docs/evidence/R12/r12-default-720p-launch.png) |
| **R13** | Three external testers gave consent to use their feedback. Tester 1 missed the Beacon interaction, so I added a “Press E to interact” prompt; on retest, they completed the mission without help. Tester 2 found the game easy to understand and finished without help. Tester 3 suggested hiding the Power Cell from direct view; after I added a barrier, they found the cell and completed the mission on retest. | [Playtest notes, revisions, and retest results](docs/evidence/R13/playtest-notes.md) |
| **R14** | Explains how `BeaconInteraction` handles player input, updates mission state, displays messages, and saves progress. The guide traces the Power Cell pickup flow, explains why it returns early, and shows how to change interaction distances or mission prompts and verify the result. | [Architecture and maintenance guide](docs/evidence/R14/r14-architecture-guide.md) |
| **R19** | Published ExplorerBeacon v0.1.1 as a public Windows x64 release. Download `ExplorerBeacon-v0.1.1-Windows-x64.zip` from Assets, extract it, and run `ExplorerBeacon.exe`. After restoring the Beacon, press `R` to restart the mission. | [GitHub Release v0.1.1](https://github.com/anguyen0344/CS110_FINAL/releases/tag/v0.1.1) · [Download and run instructions](#download-and-play) |
| **R20** | The Explorer Beacon product page includes a gameplay screenshot with alt text, credits, controls, a keyboard-accessible mission preview, and a link to the Windows x64 release. | [Live product page](https://anguyen0344.github.io/CS110_FINAL/) · [Page source](index.html) |
| **R22** | Rebuilt the Windows x64 game from the `v0.1.1` source. All three EditMode tests passed, and the rebuilt executable loaded Outpost and allowed player movement. The report also documents ZIP naming and rollback steps. | [Build and recovery report](docs/evidence/R22/r22-build-recovery.md) · [Rebuild success](docs/evidence/R22/r22-rebuild-success.png) · [EditMode test results](docs/evidence/R22/r22-editmode-tests.png) |
## Controls and mission walkthrough

| Key | Action |
| --- | --- |
| **W, A, S, D** | Move |
| **E** | Interact with the Beacon or pick up the Power Cell when nearby |
| **R** | Restart the mission after restoring the Beacon |

1. Move toward the **red Beacon**. The opening instructions disappear after
   you start moving.
2. When **Press E to interact** appears, press **E** to read the clue and
   reveal the **purple Power Cell**.
   3. Find the Power Cell and press **E** near it to pick it up.
4. Return to the Beacon and press **E**. The game displays
   **Beacon restored!**
5. Press **R** to start the mission again.

## Save and replay

Explorer Beacon saves mission progress on the current device using
Unity `PlayerPrefs`. Closing the game does not reset the mission.

- **After picking up the Power Cell:** Close and reopen the game.
  The Power Cell should stay collected, and you should still be able to
  return it to the Beacon.
- **After restoring the Beacon:** Close and reopen the game.
  The **Beacon restored!** message should appear on startup.
- **To replay in v0.1.1:** Press **R** after restoring the Beacon.
  The Outpost reloads, the opening instructions return, and the Power Cell
  stays hidden until you interact with the Beacon again.

## Open and test the Unity project

The development environment is **Unity 6 (`6000.6.10f1`), C#,
Visual Studio Code, Git, and GitHub**.

1. Clone this repository and open the `ExplorerBeacon` folder in Unity Hub.
2. Open the **Outpost** scene.
3. To start with a clean mission in the Editor, exit Play Mode, select
   **Beacon**, and choose **Reset Outpost Mission Save** from the
   **Beacon Interaction** component menu.
4. Enter Play Mode and follow the mission walkthrough above.
5. To run the range tests, open Unity's **Test Runner**, select
   **EditMode**, and run all tests. The three cases cover distances below,
   equal to, and above the interaction limit.

## Game systems

| Script | Responsibility |
| --- | --- |
| `PlayerMovement.cs` | Reads WASD input and moves the player. |
| `BeaconInteraction.cs` | Shows mission instructions and nearby prompts, reveals the Power Cell, handles pickup and Beacon restoration, and saves or resets progress. |
| `MissionRange.cs` | Checks whether the player is close enough to interact. |

## Playtest and revision

During the first playtest, a classmate reached the Beacon but asked what
to do next. I added a **Press E to interact** prompt near the Beacon.
In the retest, the player used the prompt and completed the mission
without a verbal cue. Later feedback suggested hiding the Power Cell
behind a cover, so I added one to make finding it part of the mission.
See the [R13 playtest evidence](docs/evidence/R13/) for the details.