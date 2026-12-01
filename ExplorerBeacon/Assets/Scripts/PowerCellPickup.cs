using UnityEngine;
using UnityEngine.InputSystem;

public class PowerCellPickup : MonoBehaviour
{
    public Transform player;
    public float pickupDistance = 1.5f;
    public bool IsCollected { get; private set; }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (player == null || keyboard == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= pickupDistance && keyboard.eKey.wasPressedThisFrame)
        {
            Debug.Log("Power Cell collected!");
            IsCollected = true;
            gameObject.SetActive(false);
        }
    }
}