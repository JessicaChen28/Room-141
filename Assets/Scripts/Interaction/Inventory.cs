using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Hotbar-style inventory on the Player.
/// - E on a HoldableItem stores it in the first free slot.
/// - 1..9 or the mouse wheel selects a slot; the selected item is shown in the player's hand.
/// - Q or G drops the selected item.
/// </summary>
public class Inventory : MonoBehaviour
{
    [SerializeField, Range(1, 9)] int capacity = 6;
    [Tooltip("Where the selected item is shown. Child of the camera, in front and a bit to the right.")]
    public Transform holdPoint;

    HoldableItem[] slots;
    int selected;
    GUIStyle slotStyle, slotTextStyle;

    public int Capacity => capacity;
    public int Selected => selected;
    public HoldableItem GetItem(int slot) => slots[slot];
    public bool IsFull
    {
        get { foreach (var s in slots) if (s == null) return false; return true; }
    }

    /// <summary>Raised whenever items are added, removed or the selection changes.</summary>
    public event Action Changed;

    void Awake()
    {
        slots = new HoldableItem[capacity];
        if (holdPoint == null)
        {
            var cam = GetComponentInChildren<Camera>();
            if (cam != null) holdPoint = cam.transform.Find("HoldPoint");
        }
    }

    public bool TryAdd(HoldableItem item)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null) continue;
            slots[i] = item;
            // Pick up into the selected slot if it was empty, so the item appears in hand right away.
            if (slots[selected] == item || slots[selected] == null) selected = i;
            Refresh();
            return true;
        }
        return false;
    }

    public void Select(int slot)
    {
        if (slot < 0 || slot >= slots.Length || slot == selected) return;
        selected = slot;
        Refresh();
    }

    public void DropSelected()
    {
        var item = slots[selected];
        if (item == null) return;
        slots[selected] = null;
        item.OnDropped(Camera.main != null ? Camera.main.transform.forward : transform.forward);
        Refresh();
    }

    public void Remove(HoldableItem item) //added to consume USBs once they are used
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != item) continue;
            slots[i] = null;
            Refresh();
            return;
        }
    }

    void Update()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;
        var kb = Keyboard.current;
        var mouse = Mouse.current;

        if (kb != null)
        {
            for (int i = 0; i < slots.Length; i++)
                if (kb[Key.Digit1 + i].wasPressedThisFrame) Select(i);

            if (kb.qKey.wasPressedThisFrame || kb.gKey.wasPressedThisFrame) DropSelected();
        }

        if (mouse != null)
        {
            float scroll = mouse.scroll.ReadValue().y;
            if (scroll > 0.1f) Select((selected + slots.Length - 1) % slots.Length);
            else if (scroll < -0.1f) Select((selected + 1) % slots.Length);
        }
    }

    /// <summary>Show the selected item in hand, hide the others.</summary>
    void Refresh()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null) continue;
            if (i == selected) slots[i].Equip(holdPoint);
            else slots[i].Stow(holdPoint);
        }
        Changed?.Invoke();
    }

    static void DrawBorder(Rect r, Color color, float t)
    {
        GUI.color = color;
        GUI.DrawTexture(new Rect(r.x, r.y, r.width, t), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(r.x, r.yMax - t, r.width, t), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(r.x, r.y, t, r.height), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(r.xMax - t, r.y, t, r.height), Texture2D.whiteTexture);
    }

    void OnGUI()
    {
        if (slots == null) return;
        if (slotStyle == null)
        {
            slotStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 13,
                wordWrap = true,
                normal = { textColor = Color.white }
            };
            // Text only: the box style would paint its dark background over the yellow highlight.
            slotTextStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 13,
                wordWrap = true,
                normal = { textColor = Color.white },
                hover = { textColor = Color.white }
            };
        }

        const float size = 80f, gap = 8f;
        float total = slots.Length * size + (slots.Length - 1) * gap;
        float x = (Screen.width - total) * 0.5f;
        float y = Screen.height - size - 20f;

        for (int i = 0; i < slots.Length; i++)
        {
            var rect = new Rect(x + i * (size + gap), y, size, size);
            GUI.color = i == selected ? new Color(1f, 0.9f, 0.3f, 0.95f) : new Color(0f, 0f, 0f, 0.65f);
            // The box texture is nearly black, so tinting it yellow doesn't show. Fill the selected slot instead.
            if (i == selected) GUI.DrawTexture(rect, Texture2D.whiteTexture);
            else GUI.Box(rect, GUIContent.none, slotStyle);
            GUI.color = i == selected ? Color.black : Color.white;
            string label = (i + 1) + (slots[i] != null ? "\n" + slots[i].DisplayName : "");
            GUI.Label(rect, label, slotTextStyle);

            // Gold frame around important items
            if (slots[i] != null && slots[i].TryGetComponent(out ImportantItem important) && important.IsImportant)
                DrawBorder(rect, important.OutlineColor, 3f);
        }
        GUI.color = Color.white;

        if (slots[selected] != null)
        {
            var hint = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 14 };
            GUI.Label(new Rect(0, y - 26f, Screen.width, 24f), "[Q] Drop " + slots[selected].DisplayName, hint);
        }
    }
}
