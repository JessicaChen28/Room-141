using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Add to the Phone (which also has a HoldableItem). Press F to toggle the light while it is in hand.
/// The phone is held with its screen (battery %) toward the player and the light pointing ahead.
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

    [Header("Screen")]
    [Tooltip("Center of the screen on the model, in the phone's local space.")]
    [SerializeField] Vector3 screenCenter = new Vector3(0f, 0.151f, 0.0175f);
    [SerializeField] Vector2 screenTextSize = new Vector2(0.095f, 0.06f);

    bool on;
    float battery;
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

    void LateUpdate()
    {
        bool held = IsHeld;
        screen.Show(battery, held && battery > 0f);
        if (!held) return;

        // The model's screen is on its +Z side, so turn it around to face the player.
        transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        // The light still points where the player looks.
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

        if (InputLock.IsLocked) return;
        if (barLabel == null)
            barLabel = new GUIStyle(GUI.skin.label)
            { alignment = TextAnchor.MiddleLeft, fontSize = 12, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
        var fill = battery > 20f ? new Color(0.9f, 0.65f, 0.15f, 0.9f) : new Color(0.85f, 0.2f, 0.1f, 0.95f);
        PlayerStamina.DrawBar(PlayerStamina.BarRect(2), battery / 100f, fill, "PHONE " + Mathf.CeilToInt(battery) + "%", barLabel);
    }
}
