using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Add to the Phone (which also has a HoldableItem). Press F to toggle the light while it is in hand.
/// A spotlight is created automatically if you don't assign one. When stowed, the light goes off with the phone.
/// </summary>
public class PhoneFlashlight : MonoBehaviour
{
    [SerializeField] Light beam;
    [SerializeField] bool startOn = true;
    [SerializeField] float range = 18f;
    [SerializeField] float spotAngle = 65f;
    [SerializeField] float intensity = 3f;

    bool on;
    GUIStyle hint;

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
        on = startOn;
        beam.enabled = on;
    }

    bool IsHeld => GetComponentInParent<Inventory>() != null;

    /// <summary>True while the phone is in the player's hand with the light on (read by PlayerFear).</summary>
    public bool IsLit => isActiveAndEnabled && IsHeld && on;

    void Update()
    {
        if (!IsHeld || Cursor.lockState != CursorLockMode.Locked) return;
        var kb = Keyboard.current;
        if (kb != null && kb.fKey.wasPressedThisFrame)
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
        GUI.Label(new Rect(0, Screen.height - 150f, Screen.width - 20f, 24f), "[F] Flashlight " + (on ? "off" : "on"), hint);
    }
}
