using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>One rock for the 2D balance puzzle. Configured per scale in the Inspector (see ScaleStation).</summary>
[Serializable]
public class ScaleRock
{
    public string label = "Rock";
    [Tooltip("Mass in grams. Decimals allowed (e.g. 3.25).")]
    public float weight = 4f;
    [Tooltip("Optional. Leave empty to draw a plain grey block with the label on it.")]
    public Texture2D image;
    public Color color = new Color(0.62f, 0.62f, 0.66f);

    [NonSerialized] public bool onPan;
}

/// <summary>
/// Pop-up 2D analytical balance. Call Begin(...).
/// - Drag rocks from the shelf onto the pan inside the glass chamber (the chamber door must be OPEN to reach the pan).
/// - The digital display shows the mass on the pan. TARE zeroes the display for whatever is on the pan.
/// - Draughts make the reading drift: it only settles with the door CLOSED, a moment after anything changes.
/// - Match the target mass, with the door closed, and hold it steady: the balance prints a slip with the code.
/// Same pattern as DeskSearchPuzzle / LockpickPuzzle: InputLock + cursor unlock, Esc closes.
/// </summary>
public class ScalePuzzle2D : MonoBehaviour
{
    [SerializeField] Vector2 panelSize = new Vector2(820, 540);
    [Tooltip("Seconds the target must be held, stable, before the balance prints.")]
    [SerializeField] float holdSeconds = 1.5f;
    [Tooltip("Seconds the reading keeps drifting after something changes.")]
    [SerializeField] float settleSeconds = 0.9f;
    [Tooltip("How close (in grams) the reading must be to the target.")]
    [SerializeField] float tolerance = 0.0005f;
    [SerializeField] int maxRocksOnPan = 6;

    public bool IsActive { get; private set; }

    ScaleRock[] rocks = new ScaleRock[0];
    float target, tare, lastTotal, noise, noiseTimer, settle, hold;
    string code, hint;
    float hintUntil;
    bool showWeights, showTarget, solved, doorClosed;
    Action onSolved;

    int dragging = -1;
    Vector2 dragCenter, grab;

    // layout (recomputed every OnGUI event)
    float s;
    Rect panel, chamber, body, plate, panZone, lcd, tareBtn, doorBtn, card, slip, shelf;
    Vector2 rockSize;
    Rect[] rects = new Rect[0];
    GUIStyle titleStyle, rockStyle, lcdStyle, smallStyle, cardStyle;

    bool Stable => doorClosed && settle <= 0f;

    public void Begin(ScaleRock[] rockList, float targetMass, string unlockCode, bool showRockWeights,
                      bool showTargetCard, bool alreadySolved, Action solvedCallback)
    {
        if (IsActive) return;
        rocks = rockList ?? new ScaleRock[0];
        target = targetMass;
        code = unlockCode;
        showWeights = showRockWeights;
        showTarget = showTargetCard;
        solved = alreadySolved;
        onSolved = solvedCallback;

        dragging = -1;
        hold = 0f;
        tare = 0f;
        noise = 0f;
        settle = 0f;
        doorClosed = false;
        hint = null;
        lastTotal = RightTotal();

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

    float RightTotal() { float t = 0f; foreach (var r in rocks) if (r.onPan) t += r.weight; return t; }
    int RightCount() { int c = 0; foreach (var r in rocks) if (r.onPan) c++; return c; }
    void Hint(string text) { hint = text; hintUntil = Time.unscaledTime + 2.2f; }

    void Update()
    {
        if (!IsActive) return;
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame) { Close(); return; }

        float dt = Time.unscaledDeltaTime;
        float total = RightTotal();
        if (!Mathf.Approximately(total, lastTotal)) { lastTotal = total; settle = settleSeconds; hold = 0f; }
        if (settle > 0f) settle -= dt;

        // Reading jitter: small and constant with the door open, large and fading after a change with it closed.
        noiseTimer -= dt;
        if (noiseTimer <= 0f)
        {
            noiseTimer = 0.07f;
            float amp = !doorClosed ? 0.0009f : Mathf.Clamp01(settle / settleSeconds) * 0.02f;
            noise = Stable ? 0f : UnityEngine.Random.Range(-1f, 1f) * amp;
        }

        if (solved) return;
        float net = total - tare;
        if (Stable && net > 0f && Mathf.Abs(net - target) <= tolerance)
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

        chamber = new Rect(panel.center.x - 230f * s, panel.y + 95f * s, 460f * s, 215f * s);
        body = new Rect(chamber.x - 20f * s, chamber.yMax, chamber.width + 40f * s, 112f * s);
        plate = new Rect(chamber.center.x - 95f * s, chamber.yMax - 26f * s, 190f * s, 8f * s);
        panZone = new Rect(plate.x, plate.y - 80f * s, plate.width, 80f * s);
        lcd = new Rect(body.x + 24f * s, body.y + 16f * s, 250f * s, 66f * s);
        tareBtn = new Rect(body.x + 296f * s, body.y + 18f * s, 88f * s, 40f * s);
        doorBtn = new Rect(body.x + 392f * s, body.y + 18f * s, 88f * s, 40f * s);
        card = new Rect(panel.x + 22f * s, panel.y + 105f * s, 150f * s, 110f * s);
        slip = new Rect(body.xMax + 12f * s, body.y + 6f * s, 112f * s, 100f * s);
        shelf = new Rect(panel.x + 30f * s, panel.yMax - 108f * s, panel.width - 60f * s, 84f * s);
        rockSize = new Vector2(56f * s, 46f * s);

        if (rects.Length != rocks.Length) rects = new Rect[rocks.Length];
        int onPan = RightCount();
        float step = onPan > 1 ? Mathf.Min(rockSize.x + 6f * s, (panZone.width - rockSize.x - 12f * s) / (onPan - 1)) : 0f;
        float startX = panZone.center.x - step * (onPan - 1) * 0.5f - rockSize.x * 0.5f;
        float slotW = shelf.width / Mathf.Max(1, rocks.Length);
        int k = 0;
        for (int i = 0; i < rocks.Length; i++)
        {
            if (i == dragging) rects[i] = new Rect(dragCenter - rockSize * 0.5f, rockSize);
            else if (rocks[i].onPan)
            {
                rects[i] = new Rect(startX + k * step, plate.y - rockSize.y, rockSize.x, rockSize.y);
                k++;
            }
            else rects[i] = new Rect(shelf.x + slotW * (i + 0.5f) - rockSize.x * 0.5f, shelf.center.y - rockSize.y * 0.5f, rockSize.x, rockSize.y);
        }
    }

    // ---------- drawing ----------

    static void Fill(Rect r, Color c) { GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); }

    static void Border(Rect r, Color c, float t)
    {
        Fill(new Rect(r.x, r.y, r.width, t), c);
        Fill(new Rect(r.x, r.yMax - t, r.width, t), c);
        Fill(new Rect(r.x, r.y, t, r.height), c);
        Fill(new Rect(r.xMax - t, r.y, t, r.height), c);
    }

    static string Mass(float v)
    {
        if (Mathf.Abs(v) < 0.00005f) v = 0f;
        return v.ToString("0.0000", CultureInfo.InvariantCulture) + " g";
    }

    void OnGUI()
    {
        if (!IsActive) return;
        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 20, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            rockStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 12, fontStyle = FontStyle.Bold, wordWrap = true, normal = { textColor = new Color(0.1f, 0.1f, 0.1f) } };
            lcdStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleRight, fontSize = 30, fontStyle = FontStyle.Bold, normal = { textColor = new Color(0.08f, 0.14f, 0.08f) } };
            smallStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontSize = 11, fontStyle = FontStyle.Bold, normal = { textColor = new Color(0.08f, 0.14f, 0.08f) } };
            cardStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 14, fontStyle = FontStyle.Bold, wordWrap = true, normal = { textColor = new Color(0.2f, 0.15f, 0.05f) } };
        }

        var e = Event.current;
        Compute();

        if (e.type == EventType.Repaint) Draw();
        HandleMouse(e);
        if (!IsActive) return;

        GUI.color = Color.white;
        if (GUI.Button(tareBtn, "TARE")) { tare = RightTotal(); settle = settleSeconds; hold = 0f; }
        if (GUI.Button(doorBtn, doorClosed ? "OPEN" : "CLOSE")) { doorClosed = !doorClosed; settle = settleSeconds; hold = 0f; }
        if (GUI.Button(new Rect(panel.xMax - 110f * s, panel.y + 10f * s, 100f * s, 30f * s), "Close")) Close();
    }

    void Draw()
    {
        Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0, 0, 0, 0.7f));
        Fill(panel, new Color(0.13f, 0.14f, 0.17f, 0.98f));

        GUI.color = Color.white;
        GUI.Label(new Rect(panel.x, panel.y + 8f * s, panel.width, 30f * s), "Analytical balance", titleStyle);
        bool hintOn = !string.IsNullOrEmpty(hint) && Time.unscaledTime < hintUntil;
        GUI.Label(new Rect(panel.x, panel.yMax - 22f * s, panel.width, 20f * s),
                  hintOn ? hint : "Match the target mass, close the chamber and hold steady.   [Esc] close", titleStyle);

        // target card
        Fill(card, new Color(1f, 0.95f, 0.55f));
        GUI.color = Color.white;
        GUI.Label(card, "CALIBRATION\nTARGET\n" + (showTarget ? Mass(target) : "see lab notes"), cardStyle);

        // glass chamber, pan, rocks on the pan
        Fill(chamber, new Color(0.75f, 0.88f, 0.97f, 0.10f));
        Fill(new Rect(plate.center.x - 10f * s, plate.yMax, 20f * s, chamber.yMax - plate.yMax), new Color(0.55f, 0.56f, 0.6f));
        Fill(plate, new Color(0.82f, 0.84f, 0.87f));
        for (int i = 0; i < rocks.Length; i++) if (rocks[i].onPan && i != dragging) DrawRock(i);

        // door glass over the rocks
        var door = doorClosed ? chamber : new Rect(chamber.x, chamber.y, chamber.width * 0.22f, chamber.height);
        Fill(door, new Color(0.75f, 0.9f, 1f, doorClosed ? 0.18f : 0.28f));
        Border(door, new Color(0.9f, 0.96f, 1f, 0.6f), 2f * s);
        Fill(new Rect(door.xMax - 14f * s, door.center.y - 28f * s, 6f * s, 56f * s), new Color(0.7f, 0.72f, 0.76f));
        Border(chamber, new Color(0.85f, 0.93f, 1f, 0.55f), 3f * s);

        // body, LCD
        Fill(body, new Color(0.80f, 0.82f, 0.85f));
        Fill(lcd, new Color(0.62f, 0.72f, 0.58f));
        Border(lcd, new Color(0.25f, 0.3f, 0.25f), 3f * s);
        Fill(new Rect(lcd.x + 10f * s, lcd.y + 9f * s, 10f * s, 10f * s), Stable ? new Color(0.1f, 0.6f, 0.15f) : new Color(0.4f, 0.48f, 0.38f));
        GUI.color = Color.white;
        GUI.Label(new Rect(lcd.x + 26f * s, lcd.y + 4f * s, 140f * s, 20f * s), Stable ? "STABLE" : "WAIT...", smallStyle);

        float net = RightTotal() - tare;
        GUI.Label(new Rect(lcd.x, lcd.y + 14f * s, lcd.width - 12f * s, lcd.height - 14f * s), Mass(net + noise), lcdStyle);
        if (hold > 0f && !solved)
            Fill(new Rect(lcd.x, lcd.yMax + 4f * s, lcd.width * Mathf.Clamp01(hold / holdSeconds), 4f * s), new Color(0.3f, 0.9f, 0.4f));

        // printout slip
        if (solved)
        {
            Fill(slip, new Color(0.97f, 0.97f, 0.94f));
            Border(slip, new Color(0.6f, 0.6f, 0.55f), 2f * s);
            GUI.color = Color.white;
            GUI.Label(slip, "PRINT\n" + Mass(target) + "\nCODE\n" + code, cardStyle);
        }

        // shelf and the rocks on it (dragged rock on top)
        Fill(shelf, new Color(0.2f, 0.17f, 0.14f));
        for (int i = 0; i < rocks.Length; i++) if (!rocks[i].onPan && i != dragging) DrawRock(i);
        if (dragging >= 0 && dragging < rocks.Length) DrawRock(dragging);
        GUI.color = Color.white;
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
        string text = showWeights ? rock.label + "\n" + rock.weight.ToString("0.##", CultureInfo.InvariantCulture) + " g" : rock.label;
        GUI.Label(r, text, rockStyle);
    }

    void HandleMouse(Event e)
    {
        if (e.type == EventType.MouseDown && e.button == 0)
        {
            for (int i = rocks.Length - 1; i >= 0; i--)
            {
                if (!rects[i].Contains(e.mousePosition)) continue;
                if (rocks[i].onPan && doorClosed)
                {
                    Hint("Open the chamber to reach the pan.");
                    e.Use();
                    return;
                }
                rocks[i].onPan = false;               // lifting a rock off the pan removes its mass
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
            if (panZone.Contains(dragCenter))
            {
                if (doorClosed) Hint("Open the chamber door first.");
                else if (RightCount() < maxRocksOnPan) rocks[dragging].onPan = true;
                else Hint("The pan is full.");
            }
            dragging = -1;
            e.Use();
        }
    }

    void OnDisable()
    {
        if (IsActive) { IsActive = false; InputLock.Pop(); }
    }
}