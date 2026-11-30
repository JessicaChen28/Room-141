using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Anything the player can look at and press E on. Add this to an object with a collider,
/// set the prompt text, and hook up "On Interact" in the Inspector (open a door, play a sound, toggle a light...).
/// Derive from it for custom behaviour (see HoldableItem).
/// </summary>
public class Interactable : MonoBehaviour
{
    [SerializeField] protected string prompt = "Interact";
    public UnityEvent<PlayerInteractor> onInteract;

    /// <summary>Text shown on screen while the player looks at this object. Return null/empty to hide it.</summary>
    public virtual string GetPrompt(PlayerInteractor player) => prompt;

    public virtual void Interact(PlayerInteractor player)
    {
        onInteract?.Invoke(player);
    }
}
