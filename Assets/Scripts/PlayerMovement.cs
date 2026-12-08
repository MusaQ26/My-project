
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public float speed = 5f;

    void Update()
    {
        float x = 0f;
        float z = 0f;

        if (Keyboard.current.wKey.isPressed) x = -1f;
        if (Keyboard.current.sKey.isPressed) x = 1f;
        if (Keyboard.current.aKey.isPressed) z = -1f;
        if (Keyboard.current.dKey.isPressed) z = 1f;

        Vector3 movement = new Vector3(x, 0f, z);

        if (movement.sqrMagnitude > 1f)
            movement.Normalize();

        controller.Move(movement * speed * Time.deltaTime);
    }
}
