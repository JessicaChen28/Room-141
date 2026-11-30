using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// First-person mouse look (new Input System). Put on the camera; playerBody is the object that turns left/right.
/// Esc releases the cursor, left-click grabs it again.
/// </summary>
public class MouseLook : MonoBehaviour
{
    [Tooltip("Degrees of rotation per pixel of mouse movement")]
    public float lookSpeed = 0.1f;

    public Transform playerBody;

    float pitch;

    void Start()
    {
        if (playerBody == null && transform.parent != null)
            playerBody = transform.parent;
        SetCursorLocked(true);
    }

    void LateUpdate()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        if (mouse == null) return;

        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            SetCursorLocked(false);

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (mouse.leftButton.wasPressedThisFrame)
                SetCursorLocked(true);
            return;
        }

        Vector2 delta = mouse.delta.ReadValue() * lookSpeed;

        pitch = Mathf.Clamp(pitch - delta.y, -89f, 89f);
        transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        playerBody.Rotate(Vector3.up, delta.x, Space.Self);
    }

    static void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
