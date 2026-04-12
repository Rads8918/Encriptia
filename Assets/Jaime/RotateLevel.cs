using UnityEngine;
using UnityEngine.InputSystem;

public class RotateLevel : MonoBehaviour
{
    public float rotationSpeed = 100f;

    void Update()
    {
        float dir = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) dir = 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) dir = -1f;

        transform.Rotate(0, 0, dir * rotationSpeed * Time.deltaTime);
    }
}
