using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The cafe lost-and-found lockbox (attached by KeycardSetup). E opens a keypad popup: click the buttons or
/// type the digits. The right code swings the lid open and puts the keycard in the player's inventory.
/// </summary>
public class LockboxKeypad : Interactable
{
    string code;
    HoldableItem reward;
    Transform lid;
    Vector3 hinge;

    bool popupOpen, unlocked, taken;
    string entry = "";
    string feedback;
    float feedbackUntil;
    GUIStyle title, display, button;

    /// <param name="rewardItem">Switched off until it is handed to the player.</param>
    public void Setup(string boxCode, HoldableItem rewardItem, Transform boxLid, Vector3 worldHinge)
    {
        code = boxCode;
        reward = rewardItem;
        lid = boxLid;
        hinge = worldHinge;
    }

    public override string GetPrompt(PlayerInteractor player)
    {
        if (popupOpen || taken) return null;
        return unlocked ? "Take keycard" : "Enter code";
    }

    public override void Interact(PlayerInteractor player)
    {
        if (popupOpen || taken || InputLock.IsLocked) return;
        if (unlocked) { GiveReward(player); return; }

        var goal = FindFirstObjectByType<ChangeCurrentGoal>();
        if (goal != null) goal.SetFindCodeGoal();

        entry = "";
        feedback = null;
        popupOpen = true;
        InputLock.Push();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void GiveReward(PlayerInteractor player)
    {
        if (reward == null) return;
        if (player.Inventory == null || player.Inventory.IsFull)
        {
            player.ShowMessage("Your inventory is full.");
            return;
        }
        reward.gameObject.SetActive(true); // runs its Awake before it goes into the inventory
        player.Inventory.TryAdd(reward);
        taken = true;
        player.ShowMessage("You found Professor A's keycard.");
    }

    void Update()
    {
        if (!popupOpen) return;
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.escapeKey.wasPressedThisFrame) { StartCoroutine(Close()); return; }
        if (kb.backspaceKey.wasPressedThisFrame) Erase();
        if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) Submit();
        for (int d = 0; d <= 9; d++)
        {
            Key top = d == 0 ? Key.Digit0 : Key.Digit1 + (d - 1);
            if (kb[top].wasPressedThisFrame || kb[Key.Numpad0 + d].wasPressedThisFrame) Press(d);
        }
    }

    void Press(int digit)
    {
        if (entry.Length < code.Length) entry += digit;
    }

    void Erase()
    {
        if (entry.Length > 0) entry = entry.Substring(0, entry.Length - 1);
    }

    void Submit()
    {
        if (unlocked) return;
        if (entry != code)
        {
            entry = "";
            feedback = "Wrong code";
            feedbackUntil = Time.time + 1.2f;
            return;
        }

        unlocked = true;
        var goal = FindFirstObjectByType<ChangeCurrentGoal>();
        if (goal != null) goal.SetUseKeycardGoal();
        StartCoroutine(Close());
        StartCoroutine(OpenLid());
        var player = FindAnyObjectByType<PlayerInteractor>();
        if (player != null) GiveReward(player);
    }

    IEnumerator Close()
    {
        // Wait a frame: MouseLook frees the cursor on Esc, and we want it locked again afterwards.
        yield return null;
        if (!popupOpen) yield break;
        popupOpen = false;
        InputLock.Pop();
        if (!InputLock.IsLocked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    IEnumerator OpenLid()
    {
        if (lid == null) yield break;
        float applied = 0f;
        for (float t = 0f; t < 1f;)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / 0.7f);
            float a = -100f * Mathf.SmoothStep(0f, 1f, t);
            lid.RotateAround(hinge, Vector3.forward, a - applied);
            applied = a;
            yield return null;
        }
    }

    void OnDisable()
    {
        if (!popupOpen) return;
        popupOpen = false;
        InputLock.Pop();
    }

    void OnGUI()
    {
        if (!popupOpen) return;
        if (title == null)
        {
            title = new GUIStyle(GUI.skin.label)
            { alignment = TextAnchor.MiddleCenter, fontSize = 20, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            display = new GUIStyle(title);
            button = new GUIStyle(GUI.skin.button) { fontSize = 26, fontStyle = FontStyle.Bold };
        }

        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);

        var panel = new Rect(Screen.width * 0.5f - 170, Screen.height * 0.5f - 270, 340, 540);
        GUI.color = new Color(0.12f, 0.12f, 0.15f, 0.97f);
        GUI.DrawTexture(panel, Texture2D.whiteTexture);

        GUI.color = Color.white;
        GUI.Label(new Rect(panel.x, panel.y + 10, panel.width, 30), "LOST AND FOUND", title);

        var screen = new Rect(panel.x + 25, panel.y + 50, panel.width - 50, 70);
        GUI.color = new Color(0.04f, 0.07f, 0.04f, 1f);
        GUI.DrawTexture(screen, Texture2D.whiteTexture);
        bool wrong = feedback != null && Time.time < feedbackUntil && entry.Length == 0;
        GUI.color = wrong ? new Color(1f, 0.3f, 0.2f) : new Color(0.55f, 1f, 0.6f);
        string shownText = wrong ? feedback : string.Join(" ", (entry + new string('_', code.Length - entry.Length)).ToCharArray());
        display.fontSize = wrong ? 28 : 42;
        GUI.Label(screen, shownText, display);

        GUI.color = Color.white;
        const float size = 88f, gap = 13f;
        float x0 = panel.x + (panel.width - 3 * size - 2 * gap) * 0.5f, y0 = panel.y + 138;
        string[] keys = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "<", "0", "OK" };
        for (int i = 0; i < keys.Length; i++)
        {
            var r = new Rect(x0 + i % 3 * (size + gap), y0 + i / 3 * (72f + gap), size, 72f);
            if (!GUI.Button(r, keys[i], button)) continue;
            if (keys[i] == "<") Erase();
            else if (keys[i] == "OK") Submit();
            else Press(keys[i][0] - '0');
        }

        if (GUI.Button(new Rect(panel.center.x - 70, panel.yMax - 50, 140, 36), "Close [Esc]"))
            StartCoroutine(Close());
    }
}
