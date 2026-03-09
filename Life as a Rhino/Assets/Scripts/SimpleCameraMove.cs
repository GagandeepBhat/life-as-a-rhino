using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleCameraMove : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float mouseSensitivity = 0.1f;

    private float yaw = 0f;
    private float pitch = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Vector3 startRotation = transform.eulerAngles;
        yaw = startRotation.y;
        pitch = startRotation.x;
    }

    void Update()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        yaw += mouseDelta.x * mouseSensitivity;
        pitch -= mouseDelta.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -90f, 90f);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 move = Vector3.zero;

        if (Keyboard.current.wKey.isPressed)
            move += transform.forward;
        if (Keyboard.current.sKey.isPressed)
            move -= transform.forward;
        if (Keyboard.current.aKey.isPressed)
            move -= transform.right;
        if (Keyboard.current.dKey.isPressed)
            move += transform.right;

        if (move != Vector3.zero)
        {
            transform.position += move.normalized * moveSpeed * Time.deltaTime;
        }
    }
}