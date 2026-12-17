/// <summary>
/// The scanner next to the CS office door (attached by KeycardSetup).
/// E with the keycard selected (in hand) unlocks the door and opens it.
/// </summary>
public class CardScanner : Interactable
{
    SwingDoor door;
    bool granted;

    public void Setup(SwingDoor lockedDoor)
    {
        door = lockedDoor;
    }

    static bool HoldsCard(PlayerInteractor player)
    {
        var inv = player.Inventory;
        if (inv == null) return false;
        var held = inv.GetItem(inv.Selected);
        return held != null && held.DisplayName == KeycardSetup.CardName;
    }

    public override string GetPrompt(PlayerInteractor player)
    {
        if (granted) return null;
        return HoldsCard(player) ? "Scan keycard" : "Card scanner";
    }

    public override void Interact(PlayerInteractor player)
    {
        if (granted || door == null) return;
        if (!HoldsCard(player))
        {
            player.ShowMessage("I need a keycard.");
            return;
        }

        granted = true;
        door.Unlock();
        door.SetOpen(true, player.transform.position);
        var goal = FindFirstObjectByType<ChangeCurrentGoal>();
        if (goal != null) goal.SetSolveComputerPuzzleGoal();
        player.Inventory.Remove(player.Inventory.GetItem(player.Inventory.Selected)); //added rnS
        player.ShowMessage("Access granted.");
        base.Interact(player);
    }
}
