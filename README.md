# CS110_FINAL
CS110 Final Project - An Nguyen
Development environment check: Unity 6, C#, Visual Studio Code, Git and GitHub.
## Explorer Beacon — Game Systems

| Script | Responsibility |
| --- | --- |
| `PlayerMovement.cs` | Reads WASD and moves the player. |
| `BeaconInteraction.cs` | Controls the mission: shows the opening instructions and nearby prompts, reveals the Power Cell, handles pickup and Beacon restoration, and saves mission progress. |

### How to test the mission

1. Open the `Outpost` scene. Outside Play Mode, select `Beacon` and choose **Reset Outpost Mission Save** from the **Beacon Interaction** component menu.
2. Enter Play Mode. The opening instructions should appear, and the Power Cell should be hidden.
3. Move with WASD. The opening instructions should disappear. Approach the Beacon and look for **Press E to interact**.
4. Press E near the Beacon. The clue should appear and the Power Cell should become visible.
5. Approach the Power Cell and press E. The Power Cell should disappear, and the game should tell you to return to the Beacon.
6. Return to the Beacon and press E. The game should display **Beacon restored!**
### Save and Restore Progress

Explorer Beacon uses Unity `PlayerPrefs` to save two parts of the mission on the current device: whether the player collected the Power Cell and whether the player restored the Beacon.

| Test in Unity Editor | Result |
| --- | --- |
| Pick up the Power Cell, stop Play Mode, then play again. | The Power Cell stays hidden. “Beacon restored!” does not appear yet. |
| Return to the Beacon, press E, stop Play Mode, then play again. | “Beacon restored!” appears when the scene starts. |
| Outside Play Mode, select `Beacon` and choose **Reset Outpost Mission Save** from the **Beacon Interaction** component menu. Then play again. | The Power Cell appears again, and the restored message is hidden. |

These checks were performed in the Unity Editor. Verified in the standalone Windows build: the Power Cell stayed collected after restarting, and “Beacon restored!” appeared on startup after completing the mission.
### R13 – Playtest, Revise, and Retest

**First playtest:** A classmate reached the Beacon and asked what to do next. After I told them to press E, they read the clue, collected the Power Cell, and returned to the Beacon. They pressed E again and saw “Beacon restored!”

**Change made:** Added a “Press E to interact” prompt that appears when the player approaches the Beacon.

**Retest result:** The tester saw the prompt, pressed E without a verbal cue, and completed the mission.

### R10: All 3 Unity Edit Mode tests passed for MissionRange.IsInRange, covering distances below, equal to, and above the interaction limit.