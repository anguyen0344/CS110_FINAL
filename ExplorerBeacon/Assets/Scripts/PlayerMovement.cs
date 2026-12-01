using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    public float speed = 4f;

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        float direction = 0f;
        if (keyboard.wKey.isPressed)    direction += 1f;
        if (keyboard.sKey.isPressed)  direction -= 1f;

        float horizontal = 0f;
        if (keyboard.aKey.isPressed) horizontal -= 1f;
        if (keyboard.dKey.isPressed) horizontal += 1f;

        Vector3 move = new Vector3(horizontal, 0f, direction);
        move = Vector3.ClampMagnitude(move, 1f);

            
        


        transform.position += move * speed * Time.deltaTime;
    }

   
}
