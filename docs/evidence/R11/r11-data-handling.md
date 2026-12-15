# R11 – Secure Input and Data Handling

## Missing save keys

I reset the mission save in the Unity Editor and entered Play Mode.
The game showed the starting instructions, the power cell stayed
hidden, and the beacon was not marked as restored.

[Missing save keys screenshot](r11-missing-save-keys.png)
## Invalid save value

In the R02 Windows build test, I set the Beacon completion flag
to `9` and reopened the game. The game did not show “Beacon restored!”
I returned to the Beacon and pressed E to complete the mission normally.

The game only treats `1` as completed. An unexpected value like `9`
is treated as incomplete, so the player can continue the mission.
[Invalid save value test](../R02/r02-invalid-save-start.png)
## Risk and privacy

Missing or invalid save values could make the game load the wrong
mission state. Each saved flag is treated as true only if its value
is `1`. Missing values default to `0`, and unexpected values like
`9` are treated as false so the player can continue the mission.

PlayerPrefs can be edited locally, so this save system uses it only
for three mission flags. It does not store names, email addresses,
passwords, or other private player data.v