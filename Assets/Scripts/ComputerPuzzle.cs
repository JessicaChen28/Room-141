using UnityEngine;

public class ComputerPuzzle : Interactable
{
    [SerializeField] TrapdoorSequence sequence;
    [SerializeField, Range(0, 3)] int index;
    [Tooltip("Drag the USB object from the Hierarchy that this computer needs.")]
    [SerializeField] HoldableItem requiredUsb;

    bool PlayerHasUsb(PlayerInteractor player)
    {
        var inv = player != null ? player.Inventory : null;
        if (inv == null || requiredUsb == null) return false;
        for (int i = 0; i < inv.Capacity; i++)
            if (inv.GetItem(i) == requiredUsb) return true;
        return false;
    }

    string UsbName => requiredUsb != null ? requiredUsb.DisplayName : "USB drive";

    public override string GetPrompt(PlayerInteractor player)
    {
        if (sequence.IsSolved(index)) return null;
        return PlayerHasUsb(player) ? "Insert " + UsbName : "Use computer";
    }

    public override void Interact(PlayerInteractor player)
    {
        if (!PlayerHasUsb(player))
        {
            ChangeCurrentGoal changeGoal = FindObjectOfType<ChangeCurrentGoal>();
            if (changeGoal != null) changeGoal.SetCollectUsbsGoal();
            if (player != null) player.ShowMessage("This computer needs the " + UsbName + ".");
            return;
        }

        player.Inventory.Remove(requiredUsb);
        Destroy(requiredUsb.gameObject);
        Solve(player);
    }

    public void Solve(PlayerInteractor player)
    {
        sequence.CompletePuzzle(player, index);
        onInteract?.Invoke(player);
    }
}