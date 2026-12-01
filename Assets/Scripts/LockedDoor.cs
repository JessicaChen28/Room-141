using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Put on the door (or door knob). While locked, the player must have the required item
/// SELECTED (in hand) to unlock it. Once unlocked, pressing E fires "On Interact"
/// (open the door, load the next scene, show "You escaped!", etc.).
/// </summary>
public class LockedDoor : Interactable
{
    [Tooltip("Must match the HoldableItem's display name (or its object name without '(1)').")]
    [SerializeField] string requiredItemName = "Paper Clip";
    [SerializeField] string lockedMessage = "It's locked. I need something to pick it with.";
    [SerializeField] string unlockMessage = "Click! The door is unlocked.";
    [SerializeField] bool startLocked = true;

    [Tooltip("Fires once, the moment the door is unlocked.")]
    public UnityEvent onUnlocked;

    [Tooltip("Optional. If set, unlocking requires beating this puzzle.")]
    [SerializeField] LockpickPuzzle puzzle;

    bool locked;

    void Awake()
    {
        locked = startLocked;
    }

    void Reset()
    {
        prompt = "Open door";
    }

    bool PlayerHoldsKey(PlayerInteractor player)
    {
        var inv = player.Inventory;
        if (inv == null) return false;
        var held = inv.GetItem(inv.Selected);
        return held != null && held.DisplayName == requiredItemName;
    }

    public override string GetPrompt(PlayerInteractor player)
    {
        if (!locked) return prompt;
        if (puzzle != null && puzzle.IsActive) return null;
        return PlayerHoldsKey(player) ? "Pick lock with " + requiredItemName : "Locked";
    }

    public override void Interact(PlayerInteractor player)
    {
        if (locked)
        {
            if (!PlayerHoldsKey(player))
            {
                player.ShowMessage(lockedMessage);
                return;
            }

            if (puzzle != null)
            {
                if (!puzzle.IsActive) puzzle.Begin(() => Unlock(player));
                return;
            }

            Unlock(player);
            return;
        }

        base.Interact(player);   // door is unlocked: run "On Interact"
    }

    void Unlock(PlayerInteractor player)
    {
        locked = false;
        player.ShowMessage(unlockMessage);
        onUnlocked?.Invoke();
    }
}