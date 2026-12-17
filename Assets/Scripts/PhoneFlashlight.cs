using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Add to the Phone (which also has a HoldableItem). Press F to toggle the light while it is in hand,
/// and R to flip the phone between its back (flashlight) and its screen (battery %).
/// A spotlight is created automatically if you don't assign one. When stowed, the light goes off with the phone.
/// The light uses up battery while it's on, and won't turn on at 0%. Call Recharge() to refill it (e.g. from a power bank).
/// </summary>
public class PhoneFlashlight : MonoBehaviour
{
    [SerializeField] Light beam;
    [SerializeField] bool startOn = true;
    [SerializeField] float range = 18f;
    [SerializeField] float spotAngle = 65f;
    [SerializeField] float intensity = 3f;

    [Header("Battery")]
    [Tooltip("Percent used per second with the flashlight on. 0.5 = 200 seconds of light from a full battery.")]
    [SerializeField] float drainPerSecond = 0.5f;
    [SerializeField, Range(0f, 100f)] float startBattery = 100f;

    [Header("Flip")]
    [SerializeField] float flipSeconds = 0.35f;
    [Tooltip("Center of the screen on the model, in the phone's local space.")]
    [SerializeField] Vector3 screenCenter = new Vector3(0f, 0.151f, 0.0175f);
    [SerializeField] Vector2 screenTextSize = new Vector2(0.095f, 0.06f);

    bool on;
    float battery;
    bool screenFacing;
    float flip; // 0 = back toward the player, 1 = screen toward the player
    PhoneScreen screen;
    GUIStyle hint, barLabel;

    public float Battery => battery;

    /// <summary>Add battery, in percent.</summary>
    public void Recharge(float percent)
    {
        battery = Mathf.Clamp(battery + percent, 0f, 100f);
    }

    void Awake()
    {
        if (beam == null)
        {
            var go = new GameObject("PhoneLight");
            go.transform.SetParent(transform, false);
            beam = go.AddComponent<Light>();
            beam.type = LightType.Spot;
            beam.range = range;
            beam.spotAngle = spotAngle;
            beam.intensity = intensity;
            beam.color = new Color(1f, 0.97f, 0.88f);
            beam.shadows = LightShadows.Soft;
        }
        battery = startBattery;
        on = startOn && battery > 0f;
        beam.enabled = on;
        screen = new PhoneScreen(transform, screenCenter, screenTextSize);
        screen.Show(battery, false);
    }

    void OnDisable()
    {
        // Stowed: come back out flashlight-side first.
        screenFacing = false;
        flip = 0f;
    }

    void LateUpdate()
    {
        bool held = IsHeld;
        screen.Show(battery, held && battery > 0f);
        if (!held)
        {
            screenFacing = false;
            flip = 0f;
            return;
        }

        flip = Mathf.MoveTowards(flip, screenFacing ? 1f : 0f, Time.deltaTime / Mathf.Max(0.01f, flipSeconds));
        float angle = 180f * Mathf.SmoothStep(0f, 1f, flip);
        var turn = Quaternion.Euler(0f, angle, 0f);
        // The model's pivot is at its bottom edge but on its center line, so a Y turn spins it in place.
        transform.localRotation = turn;
        // The light keeps pointing where the player looks, whichever side is showing.
        beam.transform.rotation = transform.parent.rotation;
    }

    bool IsHeld => GetComponentInParent<Inventory>() != null;

    /// <summary>True while the phone is in the player's hand with the light on (read by PlayerFear).</summary>
    public bool IsLit => isActiveAndEnabled && IsHeld && on;

    void Update()
    {
        if (!IsHeld || InputLock.IsLocked) return;

        if (on)
        {
            battery = Mathf.Max(0f, battery - drainPerSecond * Time.deltaTime);
            if (battery <= 0f)
            {
                on = false;
                beam.enabled = false;
            }
        }

        if (Cursor.lockState != CursorLockMode.Locked) return;
        var kb = Keyboard.current;
        if (kb != null && kb.rKey.wasPressedThisFrame) screenFacing = !screenFacing;
        if (kb != null && kb.fKey.wasPressedThisFrame && (on || battery > 0f))
        {
            on = !on;
            beam.enabled = on;
        }
    }

    void OnGUI()
    {
        if (!IsHeld) return; //edited
        if (hint == null) hint = new GUIStyle(GUI.skin.label) { fontSize = 14, alignment = TextAnchor.MiddleRight };
        GUI.color = Color.white;
        string text = battery <= 0f ? "Battery dead" : "[F] Flashlight " + (on ? "off" : "on");
        GUI.Label(new Rect(0, Screen.height - 150f, Screen.width - 20f, 24f), text, hint);
        GUI.Label(new Rect(0, Screen.height - 174f, Screen.width - 20f, 24f), screenFacing ? "[R] Flip to flashlight" : "[R] Check battery", hint);

        if (InputLock.IsLocked) return;
        if (barLabel == null)
            barLabel = new GUIStyle(GUI.skin.label)
            { alignment = TextAnchor.MiddleLeft, fontSize = 12, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
        var fill = battery > 20f ? new Color(0.9f, 0.65f, 0.15f, 0.9f) : new Color(0.85f, 0.2f, 0.1f, 0.95f);
        PlayerStamina.DrawBar(PlayerStamina.BarRect(2), battery / 100f, fill, "PHONE " + Mathf.CeilToInt(battery) + "%", barLabel);
    }
}
