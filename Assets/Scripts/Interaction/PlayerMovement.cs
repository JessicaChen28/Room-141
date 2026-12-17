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
    PlayerStamina stamina;
    bool sprinting;

    public float PlayerSpeed => sprinting ? fastSpeed : playerSpeed;

    void Awake()
    {
        if (characterController == null)
            characterController = GetComponent<CharacterController>();

        if (!TryGetComponent(out stamina)) stamina = gameObject.AddComponent<PlayerStamina>();
        if (!TryGetComponent(out PlayerFear _)) gameObject.AddComponent<PlayerFear>();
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

        // Only counts as sprinting while actually moving, so holding Shift standing still is free.
        sprinting = kb != null && kb.leftShiftKey.isPressed && input != Vector2.zero && stamina.CanSprint;
        stamina.Tick(sprinting, Time.deltaTime);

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
