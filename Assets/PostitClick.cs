using UnityEngine;
using UnityEngine.InputSystem;

public class PostitClick : Interactable
{
    [SerializeField] Texture2D noteImage;

    bool isOpen;

    void Reset()
    {
        prompt = "Read lecture note";
    }

    public override string GetPrompt(PlayerInteractor player) => isOpen ? null : prompt;

    public override void Interact(PlayerInteractor player) => Open();

    void OnMouseDown()
    {
        Open();
    }

    void Open()
    {
        if (isOpen || InputLock.IsLocked) return;
        if (noteImage == null)
        {
            Debug.LogWarning("PostitClick: assign a note image before opening the popup.", this);
            return;
        }

        isOpen = true;
        InputLock.Push();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (!isOpen) return;

        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            Close();
    }

    void OnGUI()
    {
        if (!isOpen) return;

        GUI.color = new Color(0f, 0f, 0f, 0.8f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float scale = Mathf.Min(Screen.width * 0.8f / noteImage.width, Screen.height * 0.72f / noteImage.height);
        Vector2 size = new Vector2(noteImage.width * scale, noteImage.height * scale);
        var imageRect = new Rect((Screen.width - size.x) * 0.5f, (Screen.height - size.y) * 0.5f, size.x, size.y);
        GUI.DrawTexture(imageRect, noteImage, ScaleMode.ScaleToFit);

        var closeRect = new Rect((Screen.width - 120f) * 0.5f, imageRect.yMax + 12f, 120f, 32f);
        if (GUI.Button(closeRect, "Close"))
            Close();
    }

    void Close()
    {
        if (!isOpen) return;

        isOpen = false;
        InputLock.Pop();
        if (!InputLock.IsLocked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void OnDisable()
    {
        Close();
    }
}
