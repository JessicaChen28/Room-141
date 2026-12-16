using UnityEngine;

/// <summary>
/// Put on a dollar bill (with a collider). Pressing E adds it to the player's PlayerWallet and removes it from the room.
/// </summary>
public class MoneyPickup : Interactable
{
    [SerializeField] int amount = 1;

    void Reset()
    {
        prompt = "Take money";
    }

    public override void Interact(PlayerInteractor player)
    {
        var wallet = player.GetComponent<PlayerWallet>();
        if (wallet == null) return;

        wallet.Add(amount);
        player.ShowMessage("+ $" + amount);
        base.Interact(player);
        gameObject.SetActive(false);
    }
}
