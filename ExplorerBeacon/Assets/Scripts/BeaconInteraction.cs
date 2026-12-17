using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class BeaconInteraction : MonoBehaviour
{
    public Transform player;
    public float interactionDistance = 2f;
    public float pickupDistance = 1.5f;
    public TMP_Text clueText;
    public TMP_Text interactPrompt;
    public GameObject powerCell;

    private const string RevealedKey = "Outpost.PowerCellRevealed";
    private const string CollectedKey = "Outpost.PowerCellCollected";
    private const string RestoredKey = "Outpost.BeaconRestored";

    private bool revealed;
    private bool collected;
    private bool restored;
    private bool showingIntro;
    private Vector3 introStartPosition;



    void Start()
    {
        restored = PlayerPrefs.GetInt(RestoredKey, 0) == 1;
        collected = restored || PlayerPrefs.GetInt(CollectedKey, 0) == 1;
        revealed = collected || PlayerPrefs.GetInt(RevealedKey, 0) == 1;

        if (powerCell != null)
            powerCell.SetActive(revealed && !collected);

        if (interactPrompt != null)
            interactPrompt.enabled = false;

        if (restored)
            ShowMessage("Beacon restored!\nPress R to restart");
        else if (revealed)
            ShowMessage(collected ? "Return to the Beacon." : "Find the missing power cell.");
        else
        {
            ShowMessage("Move with WASD. Approach the Beacon to start the mission.");

            if (player != null)
            {
                introStartPosition = player.position;
                showingIntro = true;
            }
        }
    }

    public static bool IsInRange(float distance, float maxDistance)
    {
        return MissionRange.IsInRange(distance, maxDistance);
    }

    void Update()
    {
        if (player == null || powerCell == null) return;
        if (showingIntro)
        {
            Vector3 movement = player.position - introStartPosition;
            movement.y = 0f;

            if (movement.magnitude > 0.1f)
            {
                showingIntro = false;

                if (clueText != null)
                    clueText.enabled = false;
            }
        }

        bool nearBeacon = IsInRange(
            Vector3.Distance(transform.position, player.position), interactionDistance);
        bool canPickUp = revealed && !collected && IsInRange(
            Vector3.Distance(powerCell.transform.position, player.position), pickupDistance);

        if (interactPrompt != null)
        {
            interactPrompt.text = canPickUp ? "Press E to pick up" : "Press E to interact";
            interactPrompt.enabled = !restored && (nearBeacon || canPickUp);
        }

        var keyboard = Keyboard.current;
        if (restored && keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            ResetMissionSave();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            UnityEngine.SceneManagement.SceneManager.LoadScene(scene.buildIndex);
            return;
        }
        if (restored || keyboard == null || !keyboard.eKey.wasPressedThisFrame) return;

        if (canPickUp)
        {
            collected = true;
            powerCell.SetActive(false);
            SaveFlag(CollectedKey);
            ShowMessage("Return to the Beacon.");
            return;
        }

        if (!nearBeacon) return;

        if (collected)
        {
            restored = true;
            SaveFlag(RestoredKey);
            ShowMessage("Beacon restored!\nPress R to restart");
        }
        else
        {
            if (!revealed)
            {
                revealed = true;
                powerCell.SetActive(true);
                SaveFlag(RevealedKey);
            }

            ShowMessage("Find the missing power cell.");
        }
    }

    private void ShowMessage(string message)
    {
        if (clueText == null) return;
        clueText.text = message;
        clueText.enabled = true;
    }

    private void SaveFlag(string key)
    {
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
    }

    [ContextMenu("Reset Outpost Mission Save")]
    private void ResetMissionSave()
    {
        PlayerPrefs.DeleteKey(RevealedKey);
        PlayerPrefs.DeleteKey(CollectedKey);
        PlayerPrefs.DeleteKey(RestoredKey);
        PlayerPrefs.Save();
    }
}