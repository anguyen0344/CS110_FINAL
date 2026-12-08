# CS110_FINAL
CS110 Final Project - An Nguyen
Development environment check: Unity 6, C#, Visual Studio Code, Git and GitHub.
## Explorer Beacon — Game Systems

| Script | Responsibility |
| --- | --- |
| `PlayerMovement.cs` | Reads WASD and moves the player. |
| `PowerCellPickup.cs` | Checks whether the player is close enough and presses E. Records the pickup before hiding the Power Cell. |
| `BeaconInteraction.cs` | Checks whether the player is close enough and presses E. Reads the pickup state to show either the clue or “Beacon restored!” |

### How to test the mission

1. Open the `Outpost` scene and enter Play Mode.
2. Approach the Beacon and press E. Expected: “Find the missing power cell.”
3. Approach the Power Cell and press E. Expected: the Power Cell disappears.
4. Return to the Beacon and press E. Expected: “Beacon restored!”
### Save and Restore Progress

Explorer Beacon uses Unity `PlayerPrefs` to save two parts of the mission on the current device: whether the player collected the Power Cell and whether the player restored the Beacon.

| Test in Unity Editor | Result |
| --- | --- |
| Pick up the Power Cell, stop Play Mode, then play again. | The Power Cell stays hidden. “Beacon restored!” does not appear yet. |
| Return to the Beacon, press E, stop Play Mode, then play again. | “Beacon restored!” appears when the scene starts. |
| Outside Play Mode, select `PowerCell` and choose **Reset Power Cell Save** from the **Power Cell Pickup** component menu. Then play again. | The Power Cell appears again, and the restored message is hidden. |

These checks were performed in the Unity Editor. Verified in the standalone Windows build: the Power Cell stayed collected after restarting, and “Beacon restored!” appeared on startup after completing the mission.
### R13 – Playtest, Revise, and Retest

**First playtest:** A classmate reached the Beacon and asked what to do next. After I told them to press E, they read the clue, collected the Power Cell, and returned to the Beacon. They pressed E again and saw “Beacon restored!”

**Change made:** Added a “Press E to interact” prompt that appears when the player approaches the Beacon.

**Retest result:** The tester saw the prompt, pressed E without a verbal cue, and completed the mission.