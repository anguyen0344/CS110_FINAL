using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class BeaconInteraction : MonoBehaviour
{
    public Transform player;
    public float interactionDistance = 2f;
    public TMP_Text clueText;
    public PowerCellPickup powerCell;
    void Start()
    {
        if (clueText != null)
        { clueText.enabled = false;
        }
    }
   
    void Update()
    {
        var keyboard = Keyboard.current;
        if (player == null || keyboard == null) return;
        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= interactionDistance && keyboard.eKey.wasPressedThisFrame)
        {
            if ( clueText != null)
            {
            if (powerCell != null && powerCell.IsCollected)
                { clueText.text = "Beacon restored!";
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
