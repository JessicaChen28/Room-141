using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// First-person walking with a CharacterController (new Input System).
/// WASD / arrow keys to walk, Left Shift to run, Space to jump.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private CharacterController characterController;
    [SerializeField] private float playerSpeed = 3.0f;
    [SerializeField] private float fastSpeed = 5.0f;
    [SerializeField] private float jumpHeight = 0.8f;
    [SerializeField] private float gravity = -20f;

    float verticalVelocity;

    public float PlayerSpeed
    {
        get
        {
            var kb = Keyboard.current;
            return kb != null && kb.leftShiftKey.isPressed ? fastSpeed : playerSpeed;
        }
    }

    void Awake()
    {
        if (characterController == null)
            characterController = GetComponent<CharacterController>();
    }

    void Update()
    {
        var kb = Keyboard.current;

        Vector2 input = Vector2.zero;
        bool jumpPressed = false;
        if (kb != null)
        {
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) input.y += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) input.y -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input.x += 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) input.x -= 1f;
            jumpPressed = kb.spaceKey.wasPressedThisFrame;
        }
        input = Vector2.ClampMagnitude(input, 1f);

        // Move on the ground plane, relative to where the player body faces (not the camera pitch).
        Vector3 move = (transform.right * input.x + transform.forward * input.y) * PlayerSpeed;

        if (characterController.isGrounded)
        {
            if (verticalVelocity < 0f) verticalVelocity = -2f;
            if (jumpPressed)
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        characterController.Move(move * Time.deltaTime);
    }
}
