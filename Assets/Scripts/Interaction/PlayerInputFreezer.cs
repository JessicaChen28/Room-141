using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Put on the Player. Drag your movement script, mouse-look script (and anything else that
/// reads input, e.g. head bob, sprint, jump) into "Disable While Locked".
/// They are switched off while any popup holds the InputLock.
///
/// Scripts whose class name is listed in "Auto Find Type Names" (default: MouseLook) are found
/// automatically on this object, its children (e.g. the Main Camera) and the main camera,
/// so they don't need to be dragged in by hand.
/// </summary>
public class PlayerInputFreezer : MonoBehaviour
{
    [SerializeField] Behaviour[] disableWhileLocked;
    [Tooltip("Class names of scripts to find and freeze automatically, no dragging needed.")]
    [SerializeField] string[] autoFindTypeNames = { "MouseLook" };

    readonly List<Behaviour> targets = new List<Behaviour>();

    void Awake()
    {
        if (disableWhileLocked != null)
            foreach (var b in disableWhileLocked)
                Add(b);

        var wanted = new HashSet<string>(autoFindTypeNames ?? new string[0]);
        if (wanted.Count == 0) return;

        foreach (var mb in GetComponentsInChildren<MonoBehaviour>(true))
            if (mb != this && wanted.Contains(mb.GetType().Name)) Add(mb);

        // Covers a look script on a camera that isn't parented under the Player.
        if (Camera.main != null)
            foreach (var mb in Camera.main.GetComponents<MonoBehaviour>())
                if (wanted.Contains(mb.GetType().Name)) Add(mb);

        foreach (var name in wanted)
        {
            bool found = false;
            foreach (var t in targets)
                if (t != null && t.GetType().Name == name) { found = true; break; }
            if (!found) Debug.LogWarning("PlayerInputFreezer: no script named '" + name + "' found to freeze.", this);
        }
    }

    void Add(Behaviour b)
    {
        if (b != null && !targets.Contains(b)) targets.Add(b);
    }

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

    // Safety net: while a popup is open, keep the cursor free even if some other script tries to lock it.
    void LateUpdate()
    {
        if (!InputLock.IsLocked) return;
        if (Cursor.lockState != CursorLockMode.None) Cursor.lockState = CursorLockMode.None;
        if (!Cursor.visible) Cursor.visible = true;
    }

    void Apply(bool locked)
    {
        foreach (var b in targets)
            if (b != null) b.enabled = !locked;
    }
}