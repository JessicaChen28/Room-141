using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Fear meter + its bar (bottom-left, under stamina) + the game over screen.
/// PlayerMovement adds this to the Player automatically; add it by hand if you want to tune the numbers.
/// Once the player has used the phone flashlight for the first time, fear falls while the light is on.
/// With it off, fear rises depending on how dark the room is: not at all in a bright room, fastest in the dark.
/// Inside a safe room (B141 by default) fear drains away and can't go up at all.
/// Anything else can change fear with AddFear (negative = calms down), or by using a FearSource.
/// Fear is paused while a puzzle or popup is open.
/// </summary>
public class PlayerFear : MonoBehaviour
{
    [SerializeField] float maxFear = 100f;
    [Tooltip("Fear gained per second with the flashlight off, in full darkness. 1 = 100 seconds to lose.")]
    [SerializeField] float darkPerSecond = 1f;
    [Tooltip("Fear lost per second with the flashlight on.")]
    [SerializeField] float lightCalmPerSecond = 4f;
    [Tooltip("The screen edges start pulsing red above this.")]
    [SerializeField, Range(0f, 1f)] float warningAt = 0.7f;
    [SerializeField] string gameOverTitle = "You were consumed by fear.";

    [Header("Room lighting")]
    [Tooltip("At this light level or darker, fear rises at full speed. Hallways are about 0.2-0.6.")]
    [SerializeField] float darkLevel = 0.15f;
    [Tooltip("At this light level or brighter, fear doesn't rise at all. The lobby is about 0.7.")]
    [SerializeField] float brightLevel = 0.7f;

    [Header("Safe rooms (ScienceBuilding)")]
    [Tooltip("World-space boxes where the player feels no fear. The default is Classroom B141.")]
    [SerializeField] Bounds[] safeRooms =
    {
        new Bounds(new Vector3(-87.9f, 2f, -42.4f), new Vector3(14.8f, 5.5f, 14.6f))
    };
    [SerializeField] float safeCalmPerSecond = 15f;

    float fear;
    bool hasUsedLight;
    bool safe;
    float darkness, nextLightCheck;
    Light[] lights;
    PhoneFlashlight flashlight;
    GUIStyle labelStyle, titleStyle, buttonStyle;

    public float Normalized => fear / maxFear;
    public bool GameOver { get; private set; }

    public void AddFear(float amount)
    {
        if (GameOver || (amount > 0f && InSafeRoom())) return;
        fear = Mathf.Clamp(fear + amount, 0f, maxFear);
        if (fear >= maxFear) Lose();
    }

    bool InSafeRoom()
    {
        if (safeRooms == null || gameObject.scene.name != "ScienceBuilding") return false;
        foreach (var room in safeRooms)
            if (room.Contains(transform.position)) return true;
        return false;
    }

    /// <summary>0 = bright enough to feel fine, 1 = fully dark. The player's own flashlight doesn't count.</summary>
    float MeasureDarkness()
    {
        if (lights == null) lights = FindObjectsByType<Light>(FindObjectsInactive.Include);

        float level = 0f;
        foreach (var l in lights)
        {
            if (l == null || !l.isActiveAndEnabled || l.type == LightType.Directional) continue;
            if (l.transform.IsChildOf(transform)) continue;

            Vector3 to = transform.position - l.transform.position;
            float distance = to.magnitude;
            if (distance >= l.range) continue;
            if (l.type == LightType.Spot && Vector3.Angle(l.transform.forward, to) > l.spotAngle * 0.5f) continue;

            float falloff = 1f - distance / l.range;
            level += l.intensity * falloff * falloff;
        }
        return 1f - Mathf.InverseLerp(darkLevel, brightLevel, level);
    }

    void Update()
    {
        if (GameOver || InputLock.IsLocked) return;

        safe = InSafeRoom();

        // A stowed phone is inactive, so this only finds it while it's in hand.
        if (flashlight == null || !flashlight.isActiveAndEnabled)
            flashlight = GetComponentInChildren<PhoneFlashlight>();
        bool lit = flashlight != null && flashlight.IsLit;
        if (lit) hasUsedLight = true;

        if (safe) { AddFear(-safeCalmPerSecond * Time.deltaTime); return; }
        // if (!hasUsedLight) return;
        if (lit) { AddFear(-lightCalmPerSecond * Time.deltaTime); return; }

        if (Time.time >= nextLightCheck)
        {
            nextLightCheck = Time.time + 0.2f;
            darkness = MeasureDarkness();
        }
        AddFear(darkPerSecond * darkness * Time.deltaTime);
    }

    void Lose()
    {
        GameOver = true;
        InputLock.Push();
        if (TryGetComponent(out PlayerMovement movement)) movement.enabled = false;
        foreach (var look in GetComponentsInChildren<MouseLook>()) look.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    void Retry()
    {
        Time.timeScale = 1f;
        InputLock.Pop();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnGUI()
    {
        if (labelStyle == null)
        {
            labelStyle = new GUIStyle(GUI.skin.label)
            { alignment = TextAnchor.MiddleLeft, fontSize = 12, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            titleStyle = new GUIStyle(GUI.skin.label)
            { alignment = TextAnchor.MiddleCenter, fontSize = 44, fontStyle = FontStyle.Bold, wordWrap = true, normal = { textColor = new Color(0.85f, 0.1f, 0.1f) } };
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 24 };
        }

        float w = Screen.width, h = Screen.height;
        // Higher depth = drawn further back, so the red warning stays behind the hotbar and text.
        GUI.depth = 10;
        if (GameOver)
        {
            GUI.depth = -100;
            GUI.color = new Color(0f, 0f, 0f, 0.92f);
            GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(0, h * 0.5f - 160, w, 120), gameOverTitle, titleStyle);
            if (GUI.Button(new Rect(w * 0.5f - 120, h * 0.5f + 10, 240, 60), "Try again", buttonStyle)) Retry();
            return;
        }

        if (InputLock.IsLocked) return;

        float n = Normalized;
        if (n > warningAt)
        {
            float strength = Mathf.InverseLerp(warningAt, 1f, n);
            float pulse = 0.6f + 0.4f * Mathf.Sin(Time.time * Mathf.Lerp(4f, 9f, strength));
            GUI.color = new Color(0.6f, 0f, 0f, 0.55f * Mathf.Lerp(0.4f, 1f, strength) * pulse);
            float t = h * 0.06f;
            GUI.DrawTexture(new Rect(0, 0, w, t), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(0, h - t, w, t), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(0, t, t, h - 2 * t), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(w - t, t, t, h - 2 * t), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        var fill = Color.Lerp(new Color(0.6f, 0.35f, 0.75f, 0.9f), new Color(0.85f, 0.1f, 0.1f, 0.95f), n);
        PlayerStamina.DrawBar(PlayerStamina.BarRect(0), n, fill, safe ? "FEAR (safe)" : "FEAR", labelStyle);
    }
}
