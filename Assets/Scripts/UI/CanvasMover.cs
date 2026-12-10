using UnityEngine;
using UnityEngine.InputSystem;

public class CanvasMover : MonoBehaviour
{
    public float moveSpeed = 0.5f;

    void Update()
    {
        if (Keyboard.current == null)
            return;

        Vector3 move = Vector3.zero;

        if (Keyboard.current.upArrowKey.isPressed)
            move += Vector3.up;

        if (Keyboard.current.downArrowKey.isPressed)
            move += Vector3.down;

        if (Keyboard.current.leftArrowKey.isPressed)
            move += Vector3.left;

        if (Keyboard.current.rightArrowKey.isPressed)
            move += Vector3.right;

        if (Keyboard.current.pageUpKey.isPressed)
            move += Vector3.forward;

        if (Keyboard.current.pageDownKey.isPressed)
            move += Vector3.back;

        transform.localPosition += move * moveSpeed * Time.deltaTime;
    }
}