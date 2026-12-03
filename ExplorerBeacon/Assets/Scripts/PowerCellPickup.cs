using UnityEngine;
using UnityEngine.InputSystem;

public class PowerCellPickup : MonoBehaviour
{
    public Transform player;
    public float pickupDistance = 1.5f;
    public bool IsCollected { get; private set; }

    [ContextMenu("Reset Power Cell Save")]
    private void ResetPowerCellSave()
    {
        PlayerPrefs.DeleteKey("Outpost.PowerCellCollected");
        PlayerPrefs.DeleteKey("Outpost.BeaconRestored");
        PlayerPrefs.Save();
    }
    void Start()
    {
        IsCollected = PlayerPrefs.GetInt("Outpost.PowerCellCollected", 0) == 1;
        if (IsCollected)
        {
            gameObject.SetActive(false);
        }

    }
    
    
    
    void Update()
    {
        var keyboard = Keyboard.current;
        if (player == null || keyboard == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= pickupDistance && keyboard.eKey.wasPressedThisFrame)
        {
            Debug.Log("Power Cell collected!");
            IsCollected = true;
            PlayerPrefs.SetInt("Outpost.PowerCellCollected", 1);
            PlayerPrefs.Save();
            gameObject.SetActive(false);
        }
    }
}