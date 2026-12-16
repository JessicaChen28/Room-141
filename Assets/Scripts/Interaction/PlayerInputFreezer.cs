using UnityEngine;

/// <summary>
/// Put on the Player. Drag your movement script, mouse-look script (and anything else that
/// reads input, e.g. head bob, sprint, jump) into "Disable While Locked".
/// They are switched off while any popup holds the InputLock.
/// </summary>
public class PlayerInputFreezer : MonoBehaviour
{
    [SerializeField] Behaviour[] disableWhileLocked;

    void OnEnable()
    {
        InputLock.Changed += Apply;
        Apply(InputLock.IsLocked);
    }

    void OnDisable()
    {
        InputLock.Changed -= Apply;
        Apply(false);
    }

    void Apply(bool locked)
    {
        foreach (var b in disableWhileLocked)
            if (b != null) b.enabled = !locked;
    }
}
