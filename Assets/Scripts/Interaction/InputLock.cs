using System;
using UnityEngine;

/// <summary>
/// Global "player controls are blocked" switch for popups, puzzles, menus, dialogue, etc.
/// Call InputLock.Push() when a popup opens and InputLock.Pop() when it closes.
/// It is a counter, so overlapping popups are safe: controls return only when ALL have closed.
/// </summary>
public static class InputLock
{
    static int count;

    public static bool IsLocked => count > 0;

    /// <summary>true = controls just got locked, false = just got unlocked.</summary>
    public static event Action<bool> Changed;

    public static void Push()
    {
        count++;
        if (count == 1) Changed?.Invoke(true);
    }

    public static void Pop()
    {
        if (count == 0) return;
        count--;
        if (count == 0) Changed?.Invoke(false);
    }

    // Keeps state clean if "Enter Play Mode without domain reload" is enabled.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetState()
    {
        count = 0;
        Changed = null;
    }
}
