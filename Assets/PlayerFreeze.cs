using UnityEngine;

/// <summary>
/// Put on the Player. Drag your movement + mouse-look scripts (and optionally PlayerInteractor / Inventory)
/// into the list. Point LockpickPuzzle, KeypadLockBox, CutscenePlayer and CinematicCamera events at Freeze() / Unfreeze().
/// </summary>
public class PlayerFreeze : MonoBehaviour
{
    [SerializeField] Behaviour[] disableWhileFrozen;
    int count;

    public void Freeze() { if (count++ == 0) SetAll(false); }
    public void Unfreeze() { if (count > 0 && --count == 0) SetAll(true); }

    void SetAll(bool on)
    {
        foreach (var b in disableWhileFrozen) if (b != null) b.enabled = on;
    }
}
