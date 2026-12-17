using UnityEngine;

/// <summary>
/// Sprint stamina + its bar (bottom-left). PlayerMovement adds this to the Player automatically;
/// add it by hand if you want to tune the numbers in the Inspector.
/// Running drains it, and it refills after a short pause. Emptying it completely leaves the player
/// exhausted: no sprinting until it has refilled past "Recover At".
/// </summary>
public class PlayerStamina : MonoBehaviour
{
    [SerializeField] float maxStamina = 100f;
    [Tooltip("Stamina used per second of sprinting. 20 = 5 seconds of running.")]
    [SerializeField] float drainPerSecond = 20f;
    [SerializeField] float regenPerSecond = 15f;
    [Tooltip("Seconds after sprinting stops before stamina starts to refill.")]
    [SerializeField] float regenDelay = 1f;
    [Tooltip("After running out, sprinting is blocked until the bar is this full.")]
    [SerializeField, Range(0f, 1f)] float recoverAt = 0.3f;

    float stamina;
    float regenTimer;
    GUIStyle style;

    public bool Exhausted { get; private set; }
    public bool CanSprint => !Exhausted && stamina > 0f;
    public float Normalized => stamina / maxStamina;

    void Awake()
    {
        stamina = maxStamina;
    }

    /// <summary>Called by PlayerMovement every frame.</summary>
    public void Tick(bool sprinting, float deltaTime)
    {
        if (sprinting)
        {
            stamina = Mathf.Max(0f, stamina - drainPerSecond * deltaTime);
            regenTimer = regenDelay;
            if (stamina <= 0f) Exhausted = true;
            return;
        }

        if (regenTimer > 0f) { regenTimer -= deltaTime; return; }
        stamina = Mathf.Min(maxStamina, stamina + regenPerSecond * deltaTime);
        if (Exhausted && Normalized >= recoverAt) Exhausted = false;
    }

    void OnGUI()
    {
        if (InputLock.IsLocked) return;
        if (style == null)
            style = new GUIStyle(GUI.skin.label)
            { alignment = TextAnchor.MiddleLeft, fontSize = 12, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };

        var fill = Exhausted ? new Color(0.55f, 0.55f, 0.55f, 0.9f) : new Color(0.35f, 0.75f, 0.4f, 0.9f);
        DrawBar(BarRect(1), Normalized, fill, Exhausted ? "STAMINA (exhausted)" : "STAMINA", style);
    }

    /// <summary>Bottom-left position for a bar. Row 0 is the lowest.</summary>
    public static Rect BarRect(int row)
    {
        // The inventory hotbar is centred; on a narrow screen it reaches the corner, so sit above it.
        float bottom = Screen.width < 1040 ? 150f : 20f;
        return new Rect(20, Screen.height - bottom - 20 - row * 28, 220, 20);
    }

    /// <summary>Shared with PlayerFear so both bars look the same.</summary>
    public static void DrawBar(Rect r, float amount, Color fill, string label, GUIStyle labelStyle)
    {
        var old = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.65f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = fill;
        GUI.DrawTexture(new Rect(r.x + 2, r.y + 2, (r.width - 4) * Mathf.Clamp01(amount), r.height - 4), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(r.x + 8, r.y, r.width - 8, r.height), label, labelStyle);
        GUI.color = old;
    }
}
