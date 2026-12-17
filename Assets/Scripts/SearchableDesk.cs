using UnityEngine;

/// <summary>
/// Put on a desk (object with a collider). Press E to open the 2D desk search popup.
/// - Empty desk: leave Hidden Item empty. Add a few Clutter items if you like, or none at all.
/// - Desk with the paper clip: assign Hidden Item, then put clutter ON TOP of "Hidden Item Pos"
///   so the player has to drag it away first.
/// The hiddenItem should be disabled in the scene (untick the checkbox at the top of its Inspector).
/// If no Puzzle is assigned, it falls back to the old instant search.
/// </summary>
public class SearchableDesk : Interactable
{
    [SerializeField] DeskSearchPuzzle puzzle;
    [Tooltip("Things lying on the desk, drawn in order (later ones on top).")]
    [SerializeField] DeskSearchItem[] clutter = new DeskSearchItem[0];
    [Tooltip("Where the hidden item lies on the desk. (0,0) = top-left, (1,1) = bottom-right.")]
    [SerializeField] Vector2 hiddenItemPos = new Vector2(0.5f, 0.5f);

    [SerializeField] string emptyMessage = "Nothing here.";
    [SerializeField] string foundMessage = "Oh, a paper clip!";
    [Tooltip("Leave empty for desks with nothing in them.")]
    [SerializeField] HoldableItem hiddenItem;

    bool searched;

    void Reset()
    {
        prompt = "Search";
    }

    public override string GetPrompt(PlayerInteractor player)
    {
        if (searched) return null;
        if (puzzle != null && puzzle.IsActive) return null;
        return prompt;
    }

    public override void Interact(PlayerInteractor player)
    {
        if (searched) return;

        if (hiddenItem != null && player.Inventory.IsFull)
        {
            player.ShowMessage("Inventory full");
            return;   // not searched yet, they can come back
        }

        if (puzzle == null)
        {
            InstantSearch(player);
            return;
        }
        if (puzzle.IsActive) return;

        puzzle.Begin(clutter, hiddenItem != null, hiddenItemPos,
            found: () => GiveItem(player),
            cancel: () =>
            {
                // Closing an empty desk finishes the search. A desk with the item stays searchable.
                if (hiddenItem != null) return;
                searched = true;
                player.ShowMessage(emptyMessage);
                base.Interact(player);
            });
    }

    void GiveItem(PlayerInteractor player)
    {
        hiddenItem.gameObject.SetActive(true);   // HoldableItem.Awake runs here
        if (!player.Inventory.TryAdd(hiddenItem))
        {
            hiddenItem.gameObject.SetActive(false);
            player.ShowMessage("Inventory full");
            return;
        }
        searched = true;
        player.ShowMessage(foundMessage);
        base.Interact(player);   // still fires the "On Interact" UnityEvent (sounds, etc.)
    }

    void InstantSearch(PlayerInteractor player)
    {
        if (hiddenItem != null) { GiveItem(player); return; }
        searched = true;
        player.ShowMessage(emptyMessage);
        base.Interact(player);
    }
}