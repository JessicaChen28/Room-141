using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Put on the Player (next to Inventory). Every frame it looks through the camera for an Interactable
/// within range, shows a prompt, and calls Interact() when E is pressed.
/// </summary>
public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] Camera playerCamera;
    [SerializeField] float interactRange = 3f;
    [SerializeField] LayerMask interactMask = ~0;

    public Inventory Inventory { get; private set; }

    Interactable target;
    string promptText;
    GUIStyle promptStyle;
    string messageText;
    float messageUntil;
    GUIStyle messageStyle;


    void Awake()
    {
        if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>();
        Inventory = GetComponent<Inventory>();
        if (Inventory == null) Inventory = gameObject.AddComponent<Inventory>();
    }

    void Update()
    {
        target = null;
        promptText = null;

        if (Cursor.lockState != CursorLockMode.Locked) return;

        var cam = playerCamera.transform;
        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, interactRange,
                            interactMask, QueryTriggerInteraction.Collide))
        {
            target = hit.collider.GetComponentInParent<Interactable>();
            if (target != null)
            {
                string p = target.GetPrompt(this);
                if (!string.IsNullOrEmpty(p)) promptText = "[E] " + p;
            }
        }

        if (target != null && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            target.Interact(this);
    }

    public void ShowMessage(string text, float duration = 2.5f)
    {
        messageText = text;
        messageUntil = Time.time + duration;
    }

    void OnGUI()
    {
        // Crosshair
        float cx = Screen.width * 0.5f, cy = Screen.height * 0.5f;
        GUI.color = target != null ? Color.yellow : new Color(1, 1, 1, 0.8f);
        GUI.DrawTexture(new Rect(cx - 2, cy - 2, 4, 4), Texture2D.whiteTexture);

        // Message added in rn
        if (!string.IsNullOrEmpty(messageText) && Time.time < messageUntil)
        {
            if (messageStyle == null)
                messageStyle = new GUIStyle(GUI.skin.label)
                { alignment = TextAnchor.MiddleCenter, fontSize = 26, fontStyle = FontStyle.Bold };
            var r = new Rect(0, cy - 110, Screen.width, 50);
            GUI.color = Color.black;
            GUI.Label(new Rect(r.x + 1, r.y + 1, r.width, r.height), messageText, messageStyle);
            GUI.color = Color.white;
            GUI.Label(r, messageText, messageStyle);
        }

        if (string.IsNullOrEmpty(promptText)) return;

        if (promptStyle == null)
        {
            promptStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 22,
                fontStyle = FontStyle.Bold
            };
        }
        var rect = new Rect(0, cy + 30, Screen.width, 40);
        GUI.color = Color.black;
        GUI.Label(new Rect(rect.x + 1, rect.y + 1, rect.width, rect.height), promptText, promptStyle);
        GUI.color = Color.white;
        GUI.Label(rect, promptText, promptStyle);
    }
}
