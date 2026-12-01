using UnityEngine;

/// <summary>
/// Put on a desk (object with a collider). Press E to search it once.
/// Empty desks show "Nothing here."; a desk with a hiddenItem gives it to the player.
/// The hiddenItem should be disabled in the scene (untick the checkbox at the top of its Inspector).
/// </summary>
public class SearchableDesk : Interactable
{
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
        return searched ? null : prompt;   // hide the prompt once searched
    }

    public override void Interact(PlayerInteractor player)
    {
        if (searched) return;

        if (hiddenItem != null)
        {
            if (player.Inventory.IsFull)
            {
                player.ShowMessage("Inventory full");
                return;   // not searched yet, they can come back
            }
            searched = true;
            hiddenItem.gameObject.SetActive(true);   // HoldableItem.Awake runs here
            player.Inventory.TryAdd(hiddenItem);
            player.ShowMessage(foundMessage);
        }
        else
        {
            searched = true;
            player.ShowMessage(emptyMessage);
        }

        base.Interact(player);   // still fires the "On Interact" UnityEvent (sounds, etc.)
    }
}