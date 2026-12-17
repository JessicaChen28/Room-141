using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

/// <summary>
/// One piece of clutter on a desk (papers, a book, a mug...). Configured per desk in the Inspector
/// (see SearchableDesk). Positions and sizes are fractions of the desk (0-1), so they work at any resolution.
/// </summary>
[Serializable]
public class DeskSearchItem
{
    public string label = "Papers";
    [Tooltip("Optional. Leave empty to draw a plain coloured rectangle with the label on it.")]
    public Texture2D image;
    public Color color = new Color(0.95f, 0.94f, 0.88f);
    [Tooltip("Where it starts on the desk. (0,0) = top-left, (1,1) = bottom-right.")]
    public Vector2 startCenter = new Vector2(0.5f, 0.5f);
    [Tooltip("Width and height as a fraction of the desk. Keep under ~0.6 so it can be dragged out of the way.")]
    public Vector2 size = new Vector2(0.25f, 0.2f);

    [NonSerialized] public Vector2 center;
    [NonSerialized] bool initialised;

    public void EnsureInit()
    {
        if (initialised) return;
        center = startCenter;
        initialised = true;
    }
}

/// <summary>
/// Pop-up 2D desk search. Call Begin(items, hasTarget, targetPos, onFound, onCancel).
/// The target (paper clip) is drawn UNDER the clutter. Drag items aside; click the target once it is visible.
/// Items stay where the player left them (they live in the desk's own array), so re-opening a desk keeps its state.
/// </summary>
public class DeskSearchPuzzle : MonoBehaviour
{
    [Header("Look")]
    [SerializeField] Vector2 deskSize = new Vector2(760, 460);
    [SerializeField] Color deskColor = new Color(0.45f, 0.30f, 0.18f);
    [Tooltip("Optional top-down desk picture.")]
    [SerializeField] Texture2D deskImage;
    [Tooltip("Optional picture of the paper clip.")]
    [SerializeField] Texture2D targetImage;
    [SerializeField] Color targetColor = new Color(0.75f, 0.78f, 0.82f);
    [Tooltip("Size of the target in screen pixels.")]
    [SerializeField] Vector2 targetSize = new Vector2(64, 28);

    [Tooltip("Hook these up to PlayerFreeze if you still use it. LockpickPuzzle-style InputLock is already handled in code.")]
    public UnityEvent onOpened;
    public UnityEvent onClosed;

    public bool IsActive { get; private set; }

    DeskSearchItem[] items = new DeskSearchItem[0];
    bool hasTarget;
    Vector2 targetPos;
    Action onFound, onCancel;
    int dragging = -1;
    Vector2 grabOffset;
    GUIStyle titleStyle, itemStyle;

    public void Begin(DeskSearchItem[] deskItems, bool targetHere, Vector2 targetNormalizedPos,
                      Action found, Action cancel = null)
    {
        if (IsActive) return;
        items = deskItems ?? new DeskSearchItem[0];
        foreach (var it in items) it.EnsureInit();
        hasTarget = targetHere;
        targetPos = targetNormalizedPos;
        onFound = found;
        onCancel = cancel;
        dragging = -1;

        IsActive = true;
        InputLock.Push();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        onOpened?.Invoke();
    }

    void Close(bool success)
    {
        IsActive = false;
        dragging = -1;
        InputLock.Pop();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        onClosed?.Invoke();
        if (success) onFound?.Invoke();
        else onCancel?.Invoke();
    }

    void Update()
    {
        if (!IsActive) return;
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame) Close(false);
    }

    // ---------- geometry ----------

    static Rect ItemRect(DeskSearchItem it, Rect desk)
    {
        var s = new Vector2(it.size.x * desk.width, it.size.y * desk.height);
        var c = new Vector2(desk.x + it.center.x * desk.width, desk.y + it.center.y * desk.height);
        return new Rect(c - s * 0.5f, s);
    }

    Rect TargetRect(Rect desk, float scale)
    {
        var s = targetSize * scale;
        var c = new Vector2(desk.x + targetPos.x * desk.width, desk.y + targetPos.y * desk.height);
        return new Rect(c - s * 0.5f, s);
    }

    // ---------- drawing ----------

    static void Fill(Rect r, Color c)
    {
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
    }

    static void Border(Rect r, Color c, float t)
    {
        Fill(new Rect(r.x, r.y, r.width, t), c);
        Fill(new Rect(r.x, r.yMax - t, r.width, t), c);
        Fill(new Rect(r.x, r.y, t, r.height), c);
        Fill(new Rect(r.xMax - t, r.y, t, r.height), c);
    }

    void OnGUI()
    {
        if (!IsActive) return;

        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label)
            { alignment = TextAnchor.MiddleCenter, fontSize = 20, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            itemStyle = new GUIStyle(GUI.skin.label)
            { alignment = TextAnchor.MiddleCenter, fontSize = 14, fontStyle = FontStyle.Bold, wordWrap = true, normal = { textColor = new Color(0.15f, 0.15f, 0.15f) } };
        }

        var e = Event.current;
        float scale = Mathf.Min(1f, Screen.width * 0.92f / deskSize.x, Screen.height * 0.78f / deskSize.y);
        var size = deskSize * scale;
        var desk = new Rect((Screen.width - size.x) * 0.5f, (Screen.height - size.y) * 0.5f, size.x, size.y);

        if (e.type == EventType.Repaint)
        {
            Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0, 0, 0, 0.7f));
            Fill(new Rect(desk.x - 8, desk.y - 8, desk.width + 16, desk.height + 16), new Color(0.2f, 0.12f, 0.07f));

            if (deskImage != null) { GUI.color = Color.white; GUI.DrawTexture(desk, deskImage, ScaleMode.ScaleAndCrop); }
            else Fill(desk, deskColor);

            GUI.color = Color.white;
            GUI.Label(new Rect(desk.x, desk.y - 52, desk.width, 36), "Searching the desk...", titleStyle);
            GUI.Label(new Rect(desk.x, desk.yMax + 14, desk.width - 130, 30),
                      "Drag things aside to look underneath.   [Esc] close", titleStyle);

            // Target sits under everything else.
            if (hasTarget)
            {
                var t = TargetRect(desk, scale);
                if (targetImage != null) { GUI.color = Color.white; GUI.DrawTexture(t, targetImage, ScaleMode.ScaleToFit); }
                else { Fill(t, targetColor); Border(t, new Color(0.35f, 0.37f, 0.4f), 2f); }
            }

            for (int i = 0; i < items.Length; i++) DrawItem(items[i], desk, i == dragging);
            GUI.color = Color.white;
        }

        HandleMouse(e, desk, scale);
        if (!IsActive) return;

        GUI.color = Color.white;
        if (GUI.Button(new Rect(desk.xMax - 110, desk.yMax + 14, 110, 34), "Close")) Close(false);
    }

    void DrawItem(DeskSearchItem it, Rect desk, bool lifted)
    {
        var r = ItemRect(it, desk);
        float off = lifted ? 10f : 4f;
        Fill(new Rect(r.x + off, r.y + off, r.width, r.height), new Color(0, 0, 0, lifted ? 0.4f : 0.3f));

        if (it.image != null) { GUI.color = Color.white; GUI.DrawTexture(r, it.image, ScaleMode.StretchToFill); }
        else
        {
            Fill(r, it.color);
            Border(r, new Color(0, 0, 0, 0.35f), 2f);
            GUI.color = Color.white;
            GUI.Label(r, it.label, itemStyle);
        }
    }

    void HandleMouse(Event e, Rect desk, float scale)
    {
        if (e.type == EventType.MouseDown && e.button == 0 && desk.Contains(e.mousePosition))
        {
            // Top-most item under the cursor wins (last in the array = drawn on top).
            for (int i = items.Length - 1; i >= 0; i--)
            {
                var r = ItemRect(items[i], desk);
                if (!r.Contains(e.mousePosition)) continue;

                var it = items[i];
                for (int j = i; j < items.Length - 1; j++) items[j] = items[j + 1];   // bring to front
                items[items.Length - 1] = it;
                dragging = items.Length - 1;
                grabOffset = e.mousePosition - r.center;
                e.Use();
                return;
            }

            // Nothing on top of the target at this spot: the player can grab it.
            if (hasTarget && TargetRect(desk, scale).Contains(e.mousePosition))
            {
                e.Use();
                Close(true);
            }
        }
        else if (e.type == EventType.MouseDrag && dragging >= 0 && dragging < items.Length)
        {
            var it = items[dragging];
            Vector2 c = e.mousePosition - grabOffset;
            float nx = (c.x - desk.x) / desk.width;
            float ny = (c.y - desk.y) / desk.height;
            float hx = it.size.x * 0.5f, hy = it.size.y * 0.5f;
            // Keep the item on the desk: it snaps to the edge instead of leaving.
            it.center = new Vector2(Mathf.Clamp(nx, hx, Mathf.Max(hx, 1f - hx)),
                                    Mathf.Clamp(ny, hy, Mathf.Max(hy, 1f - hy)));
            e.Use();
        }
        else if (e.type == EventType.MouseUp && e.button == 0)
        {
            dragging = -1;
        }
    }

    // safety net if destroyed or disabled while open (same pattern as LockpickPuzzle)
    void OnDisable()
    {
        if (IsActive) { IsActive = false; InputLock.Pop(); }
    }
}
