using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

/// <summary>
/// Pop-up timing puzzle. Call Begin(onSuccess). Space / click "Pick" when the marker is in the green zone.
/// </summary>
public class LockpickPuzzle : MonoBehaviour
{
    [SerializeField] int pinsRequired = 3;
    [SerializeField] float markerSpeed = 1.0f;          // bar-lengths per second
    [SerializeField, Range(0.05f, 0.5f)] float zoneWidth = 0.2f;
    [SerializeField, Range(0.5f, 1f)] float zoneShrink = 0.8f;   // multiplier per pin set

    [Tooltip("Use these to freeze/unfreeze your player movement + mouse look.")]

    [SerializeField] PlayerInteractor player;

    public UnityEvent onOpened;
    public UnityEvent onClosed;

    public bool IsActive { get; private set; }

    Action onSuccess;
    float pos, zoneStart, currentWidth;
    int dir = 1, pinsDone;
    string feedback;
    float feedbackUntil;
    GUIStyle label;

    public void Begin(Action success)
    {
        if (IsActive) return;
        onSuccess = success;
        pinsDone = 0;
        currentWidth = zoneWidth;
        pos = 0f; dir = 1;
        feedback = null;
        NewZone();

        IsActive = true;
        InputLock.Push();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        onOpened?.Invoke();
    }

    void NewZone() => zoneStart = UnityEngine.Random.Range(0.1f, 0.9f - currentWidth);

    void Close(bool success)
    {
        IsActive = false;
        InputLock.Pop();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        onClosed?.Invoke();
        if (success) onSuccess?.Invoke();
    }

    void Update()
    {
        if (!IsActive) return;

        pos += dir * markerSpeed * Time.deltaTime;
        if (pos >= 1f) { pos = 1f; dir = -1; }
        else if (pos <= 0f) { pos = 0f; dir = 1; }

        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.escapeKey.wasPressedThisFrame) { Close(false); return; }
        if (kb.spaceKey.wasPressedThisFrame) Attempt();
    }

    void Attempt()
    {
        if (pos >= zoneStart && pos <= zoneStart + currentWidth)
        {
            pinsDone++;
            feedback = "Pin set!";
            feedbackUntil = Time.time + 0.6f;
            if (pinsDone >= pinsRequired) { 
                ConsumeLockpick();
                Close(true); 
                return; }
            currentWidth *= zoneShrink;
            NewZone();
        }
        else
        {
            pinsDone = 0;
            currentWidth = zoneWidth;
            feedback = "Missed! Pins reset.";
            feedbackUntil = Time.time + 0.8f;
            NewZone();
        }
    }

    void OnGUI()
    {
        if (!IsActive) return;
        if (label == null)
            label = new GUIStyle(GUI.skin.label)
            { alignment = TextAnchor.MiddleCenter, fontSize = 20, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };

        // Dim background
        GUI.color = new Color(0, 0, 0, 0.6f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);

        var panel = new Rect(Screen.width * 0.5f - 280, Screen.height * 0.5f - 150, 560, 300);
        GUI.color = new Color(0.12f, 0.12f, 0.15f, 0.97f);
        GUI.DrawTexture(panel, Texture2D.whiteTexture);

        GUI.color = Color.white;
        GUI.Label(new Rect(panel.x, panel.y + 10, panel.width, 36), "Picking the lock...", label);
        GUI.Label(new Rect(panel.x, panel.y + 44, panel.width, 28),
                  $"Pins: {pinsDone} / {pinsRequired}     [Space] pick   [Esc] cancel", label);

        // Bar
        var bar = new Rect(panel.x + 40, panel.y + 110, panel.width - 80, 40);
        GUI.color = new Color(0.3f, 0.3f, 0.35f);
        GUI.DrawTexture(bar, Texture2D.whiteTexture);

        GUI.color = new Color(0.2f, 0.85f, 0.3f);
        GUI.DrawTexture(new Rect(bar.x + zoneStart * bar.width, bar.y, currentWidth * bar.width, bar.height),
                        Texture2D.whiteTexture);

        GUI.color = Color.yellow;
        GUI.DrawTexture(new Rect(bar.x + pos * bar.width - 3, bar.y - 8, 6, bar.height + 16),
                        Texture2D.whiteTexture);

        GUI.color = Color.white;
        if (!string.IsNullOrEmpty(feedback) && Time.time < feedbackUntil)
            GUI.Label(new Rect(panel.x, panel.y + 165, panel.width, 30), feedback, label);

        if (GUI.Button(new Rect(panel.center.x - 120, panel.y + 215, 110, 40), "Pick")) Attempt();
        if (GUI.Button(new Rect(panel.center.x + 10, panel.y + 215, 110, 40), "Cancel")) Close(false);
    }

    // safety net if puzzle is destroyed or disabled while open

    void ConsumeLockpick()
    {
        var inv = player != null ? player.Inventory : null;
        if (inv == null)
        {
            var found = FindFirstObjectByType<PlayerInteractor>();
            inv = found != null ? found.Inventory : null;
        }
        if (inv == null) { Debug.LogWarning("ConsumeLockpick: no player inventory found."); return; }

        for (int i = 0; i < inv.Capacity; i++)
        {
            var item = inv.GetItem(i);
            if (item == null) continue;
            Debug.Log("Inventory slot " + i + ": " + item.name);

            if (item.name.ToLower().Contains("paper clip"))
            {
                inv.Remove(item);
                Destroy(item.gameObject);
                Debug.Log("Paper clip removed.");
                return;
            }
        }
        Debug.LogWarning("ConsumeLockpick: no item named 'Paper Clip' in the inventory.");
    }
    void OnDisable()                            
    {                                           
        if (IsActive) { IsActive = false; InputLock.Pop(); }
    }
}