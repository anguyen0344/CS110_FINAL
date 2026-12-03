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
