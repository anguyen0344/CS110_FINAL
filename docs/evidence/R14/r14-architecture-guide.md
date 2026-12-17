# R14 – Architecture and Maintenance Guide

`BeaconInteraction` is the main mission controller. It checks the
player's distance, handles the E key, updates the mission state,
shows instructions, and saves progress.

```mermaid
flowchart TD
    A["Press E before mission completion"] --> B{"Can pick up the Power Cell?"}
    B -- Yes --> C["Hide cell, save CollectedKey, and prompt return"]
    B -- No --> D{"Near the Beacon?"}
    D -- No --> E["Ignore the interaction"]
    D -- Yes --> F{"Power Cell collected?"}
    F -- Yes --> G["Save RestoredKey and show Beacon restored!"]
    F -- No --> H["Reveal and save the cell if hidden, then show the clue"]
```

`SaveFlag()` writes `1` to PlayerPrefs for the milestone that was
reached. `ShowMessage()` updates the clue text. These two helpers
keep saving and UI updates separate from the mission decisions.
## Why pickup returns early

After collecting the Power Cell, the controller saves `CollectedKey`,
shows “Return to the Beacon,” and returns. This prevents the same
E press from also restoring the Beacon if the player is in range
of both objects.
## Maintenance Guide

- To change how close the player must be to use the Beacon, adjust
  `interactionDistance` on the `BeaconInteraction` component.
  Test that E works inside the range and does nothing outside it.
- To change how close the player must be to pick up the Power Cell,
  adjust `pickupDistance`. Use a fresh mission save and test that
  the revealed cell can only be picked up within that range.
- To change mission instructions, edit the text passed to
  `ShowMessage()` in `BeaconInteraction.cs`. Play through the
  mission and check that each message appears at the right step.
  
  ## R09 — Modular Architecture

```mermaid
flowchart TD
    Input["Keyboard input"] --> Move["PlayerMovement — moves the player with WASD"]
    Input --> Mission["BeaconInteraction — handles interactions and mission state"]
    Mission --> Range["MissionRange — checks interaction distances"]
    Mission --> Save["PlayerPrefs — stores mission progress"]
    Mission --> UI["Mission UI — shows prompts and progress"]
```

In v0.1.1, I added the R key to restart a completed mission. The
change was made in `BeaconInteraction.cs` and reused the existing
save-reset method. `PlayerMovement.cs` did not need to change.