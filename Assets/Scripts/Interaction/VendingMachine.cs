using UnityEngine;

/// <summary>
/// A vending machine that sells one item. Press E with enough money in the PlayerWallet
/// and the item goes into the player's Inventory.
/// </summary>
public class VendingMachine : Interactable
{
    [SerializeField] int price = 5;
    [Tooltip("The item shown inside the machine. Hidden once it's bought.")]
    [SerializeField] GameObject displayItem;
    [Tooltip("The item the player receives. Leave it inactive in the scene.")]
    [SerializeField] HoldableItem item;

    bool sold;

    public override string GetPrompt(PlayerInteractor player)
    {
        if (sold || item == null) return null;
        return "Buy " + item.DisplayName + " ($" + price + ")";
    }

    public override void Interact(PlayerInteractor player)
    {
        if (sold || item == null) return;

        var wallet = player.GetComponent<PlayerWallet>();
        int money = wallet != null ? wallet.Money : 0;
        if (money < price)
        {
            player.ShowMessage("I need $" + price + ". I have $" + money + ".");
            return;
        }
        if (player.Inventory == null || player.Inventory.IsFull)
        {
            player.ShowMessage("My hands are full. I should drop something first.");
            return;
        }

        wallet.TrySpend(price);
        sold = true;
        if (displayItem != null) displayItem.SetActive(false);
        item.gameObject.SetActive(true);
        player.Inventory.TryAdd(item);
        player.ShowMessage("I got the " + item.DisplayName.ToLower() + "!");
        base.Interact(player);
    }
}
