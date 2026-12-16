using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>One rock for the 2D scale puzzle. Configured per scale in the Inspector (see ScaleStation).</summary>
[Serializable]
public class ScaleRock
{
    public string label = "Rock";
    [Tooltip("Mass in grams (whole number).")]
    public int weight = 4;
    [Tooltip("Optional. Leave empty to draw a plain grey block with the label on it.")]
    public Texture2D image;
    public Color color = new Color(0.62f, 0.62f, 0.66f);

    [NonSerialized] public bool onPan;
}

/// <summary>
/// Pop-up 2D balance scale. Call Begin(...). Drag rocks from the shelf onto the right pan (drag them off to remove).
/// The beam tilts toward the heavier side. Hold it level for "Hold Seconds" and the display shows the code.
/// Same pattern as DeskSearchPuzzle / LockpickPuzzle: uses InputLock + cursor unlock, Esc closes.
/// </summary>
public class ScalePuzzle2D : MonoBehaviour
{
    [SerializeField] Vector2 panelSize = new Vector2(820, 540);
    [Tooltip("Degrees the beam tilts per gram of difference.")]
    [SerializeField] float degreesPerGram = 2f;
    [SerializeField] float maxTilt = 14f;
    [SerializeField] float holdSeconds = 1.5f;
    [SerializeField] int maxRocksOnPan = 6;

    public bool IsActive { get; private set; }

    ScaleRock[] rocks = new ScaleRock[0];
    int reference;
    string code;
    bool showWeights, solved;
    Action onSolved;

    int dragging = -1;
    Vector2 dragCenter, grab;
    float angle, hold;

    // layout (recomputed every OnGUI event)
    float s, arm;
    Rect panel, shelf, leftPanRect, rightPanRect;
    Vector2 pivot, leftEnd, rightEnd, rockSize;
    Rect[] rects = new Rect[0];
    GUIStyle titleStyle, rockStyle, displayStyle;

    public void Begin(ScaleRock[] rockList, int referenceWeight, string unlockCode,
                      bool showRockWeights, bool alreadySolved, Action solvedCallback)
    {
        if (IsActive) return;
        rocks = rockList ?? new ScaleRock[0];
        reference = referenceWeight;
        code = unlockCode;
        showWeights = showRockWeights;
        solved = alreadySolved;
        onSolved = solvedCallback;
        dragging = -1;
        hold = 0f;
        angle = 0f;

        IsActive = true;
        InputLock.Push();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Close()
    {
        IsActive = false;
        dragging = -1;
        InputLock.Pop();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    int RightTotal() { int t = 0; foreach (var r in rocks) if (r.onPan) t += r.weight; return t; }
    int RightCount() { int c = 0; foreach (var r in rocks) if (r.onPan) c++; return c; }

    void Update()
    {
        if (!IsActive) return;
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame) { Close(); return; }

        float dt = Time.unscaledDeltaTime;
        int right = RightTotal();
        int diff = right - reference;
        float target = Mathf.Clamp(diff * degreesPerGram, -maxTilt, maxTilt);
        angle = Mathf.Lerp(angle, target, 1f - Mathf.Exp(-5f * dt));

        if (solved) return;
        if (right > 0 && diff == 0)
        {
            hold += dt;
            if (hold >= holdSeconds) { solved = true; onSolved?.Invoke(); }
        }
        else hold = 0f;
    }

    // ---------- layout ----------

    void Compute()
    {
        s = Mathf.Min(1f, Screen.width * 0.95f / panelSize.x, Screen.height * 0.95f / panelSize.y);
        var size = panelSize * s;
        panel = new Rect((Screen.width - size.x) * 0.5f, (Screen.height - size.y) * 0.5f, size.x, size.y);
        pivot = new Vector2(panel.center.x, panel.y + 125f * s);
        arm = 240f * s;

        float rad = angle * Mathf.Deg2Rad;
        var dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * arm;   // positive angle = right side goes down
        leftEnd = pivot - dir;
        rightEnd = pivot + dir;

        var pad = new Vector2(200f * s, 78f * s);
        leftPanRect = new Rect(leftEnd.x - pad.x * 0.5f, leftEnd.y + 40f * s, pad.x, pad.y);
        rightPanRect = new Rect(rightEnd.x - pad.x * 0.5f, rightEnd.y + 40f * s, pad.x, pad.y);
        shelf = new Rect(panel.x + 30f * s, panel.yMax - 120f * s, panel.width - 60f * s, 100f * s);
        rockSize = new Vector2(56f * s, 46f * s);

        if (rects.Length != rocks.Length) rects = new Rect[rocks.Length];
        int onPan = RightCount();
        float step = onPan > 1 ? Mathf.Min(rockSize.x + 6f * s, (rightPanRect.width - rockSize.x - 12f * s) / (onPan - 1)) : 0f;
        float startX = rightPanRect.center.x - step * (onPan - 1) * 0.5f - rockSize.x * 0.5f;
        float slotW = shelf.width / Mathf.Max(1, rocks.Length);
        int k = 0;
        for (int i = 0; i < rocks.Length; i++)
        {
            if (i == dragging) rects[i] = new Rect(dragCenter - rockSize * 0.5f, rockSize);
            else if (rocks[i].onPan)
            {
                rects[i] = new Rect(startX + k * step, rightPanRect.yMax - 8f * s - rockSize.y, rockSize.x, rockSize.y);
                k++;
            }
            else rects[i] = new Rect(shelf.x + slotW * (i + 0.5f) - rockSize.x * 0.5f, shelf.center.y - rockSize.y * 0.5f, rockSize.x, rockSize.y);
        }
    }

    // ---------- drawing ----------

    static void Fill(Rect r, Color c) { GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); }

    void OnGUI()
    {
        if (!IsActive) return;
        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 20, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            rockStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 12, fontStyle = FontStyle.Bold, wordWrap = true, normal = { textColor = new Color(0.1f, 0.1f, 0.1f) } };
            displayStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 30, fontStyle = FontStyle.Bold };
        }

        var e = Event.current;
        Compute();

        if (e.type == EventType.Repaint) Draw();
        HandleMouse(e);
        if (!IsActive) return;

        GUI.color = Color.white;
        if (GUI.Button(new Rect(panel.xMax - 110f * s, panel.y + 10f * s, 100f * s, 30f * s), "Close")) Close();
    }

    void Draw()
    {
        Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0, 0, 0, 0.7f));
        Fill(panel, new Color(0.13f, 0.14f, 0.17f, 0.98f));

        GUI.color = Color.white;
        GUI.Label(new Rect(panel.x, panel.y + 8f * s, panel.width, 30f * s), "Calibration scale", titleStyle);
        GUI.Label(new Rect(panel.x, panel.yMax - 20f * s - 4f, panel.width, 20f * s),
                  "Drag rocks onto the right pan until the beam is level.   [Esc] close", titleStyle);

        // display
        var box = new Rect(panel.center.x - 110f * s, panel.y + 46f * s, 220f * s, 46f * s);
        Fill(box, new Color(0.03f, 0.05f, 0.03f));
        displayStyle.normal.textColor = solved ? new Color(0.3f, 1f, 0.4f) : new Color(0.25f, 0.45f, 0.3f);
        GUI.color = Color.white;
        GUI.Label(box, solved ? code : (hold > 0f ? "HOLD..." : "----"), displayStyle);

        // stand + beam
        Fill(new Rect(pivot.x - 7f * s, pivot.y, 14f * s, 230f * s), new Color(0.35f, 0.35f, 0.38f));
        Fill(new Rect(pivot.x - 90f * s, pivot.y + 226f * s, 180f * s, 12f * s), new Color(0.3f, 0.3f, 0.33f));

        var old = GUI.matrix;
        GUIUtility.RotateAroundPivot(angle, pivot);
        Fill(new Rect(pivot.x - arm - 10f * s, pivot.y - 5f * s, arm * 2f + 20f * s, 10f * s), new Color(0.75f, 0.62f, 0.25f));
        GUI.matrix = old;

        DrawPan(leftEnd, leftPanRect);
        DrawPan(rightEnd, rightPanRect);

        // reference specimen on the left pan
        var spec = new Rect(leftPanRect.center.x - 38f * s, leftPanRect.yMax - 8f * s - 54f * s, 76f * s, 54f * s);
        Fill(spec, new Color(0.35f, 0.7f, 0.85f));
        GUI.color = Color.white;
        GUI.Label(spec, "Specimen\n" + reference + " g", rockStyle);

        // shelf
        Fill(shelf, new Color(0.2f, 0.17f, 0.14f));

        for (int i = 0; i < rocks.Length; i++) if (i != dragging) DrawRock(i);
        if (dragging >= 0 && dragging < rocks.Length) DrawRock(dragging);
        GUI.color = Color.white;
    }

    void DrawPan(Vector2 end, Rect pan)
    {
        Fill(new Rect(end.x - 1.5f * s, end.y, 3f * s, pan.yMax - end.y), new Color(0.6f, 0.6f, 0.62f));
        Fill(new Rect(pan.x, pan.yMax - 8f * s, pan.width, 8f * s), new Color(0.7f, 0.7f, 0.72f));
    }

    void DrawRock(int i)
    {
        var r = rects[i];
        var rock = rocks[i];
        float off = i == dragging ? 8f : 3f;
        Fill(new Rect(r.x + off, r.y + off, r.width, r.height), new Color(0, 0, 0, 0.35f));
        if (rock.image != null) { GUI.color = Color.white; GUI.DrawTexture(r, rock.image, ScaleMode.StretchToFill); }
        else Fill(r, rock.color);

        GUI.color = Color.white;
        string text = showWeights ? rock.label + "\n" + rock.weight + " g" : rock.label;
        GUI.Label(r, text, rockStyle);
    }

    void HandleMouse(Event e)
    {
        if (e.type == EventType.MouseDown && e.button == 0)
        {
            for (int i = rocks.Length - 1; i >= 0; i--)
            {
                if (!rects[i].Contains(e.mousePosition)) continue;
                rocks[i].onPan = false;               // lifting a rock off the pan removes its weight
                dragging = i;
                grab = e.mousePosition - rects[i].center;
                dragCenter = e.mousePosition - grab;
                e.Use();
                return;
            }
        }
        else if (e.type == EventType.MouseDrag && dragging >= 0)
        {
            dragCenter = e.mousePosition - grab;
            e.Use();
        }
        else if (e.type == EventType.MouseUp && e.button == 0 && dragging >= 0)
        {
            if (rightPanRect.Contains(dragCenter) && RightCount() < maxRocksOnPan)
                rocks[dragging].onPan = true;
            dragging = -1;
            e.Use();
        }
    }

    void OnDisable()
    {
        if (IsActive) { IsActive = false; InputLock.Pop(); }
    }
}
