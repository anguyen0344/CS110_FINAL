using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class BeaconInteraction : MonoBehaviour
{
    public Transform player;
    public float interactionDistance = 2f;
    public TMP_Text clueText;
    public PowerCellPickup powerCell;
    public TMP_Text interactPrompt;
    void Start()
    {
        if (clueText != null)
        {
            bool restored = PlayerPrefs.GetInt("Outpost.BeaconRestored", 0) == 1;

            if (restored)
            {
                clueText.text = "Beacon restored!";
            }

            clueText.enabled = restored;
        }
    }
   
    void Update()
    {
        var keyboard = Keyboard.current;
        if (player == null || keyboard == null) return;
        float distance = Vector3.Distance(transform.position, player.position);
        if (interactPrompt != null)
        {
            interactPrompt.enabled = distance <= interactionDistance;
        }
        if (distance <= interactionDistance && keyboard.eKey.wasPressedThisFrame)
        {
            if ( clueText != null)
            {
            if (powerCell != null && powerCell.IsCollected)
                {
                    PlayerPrefs.SetInt("Outpost.BeaconRestored", 1);
                    PlayerPrefs.Save();
                    
                    clueText.text = "Beacon restored!";
                }
                else
                {
                    clueText.text = "Find the missing power cell.";
                }
               
                clueText.enabled = true;
            }
        }
    }
}
