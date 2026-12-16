using UnityEngine;

/// <summary>
/// Placeholder for a computer puzzle: pressing E marks it as solved.
/// When the real puzzle exists, open it from Interact() and call Solve(player) once the player beats it.
/// </summary>
public class ComputerPuzzle : Interactable
{
    [SerializeField] TrapdoorSequence sequence;
    [SerializeField, Range(0, 3)] int index;

    public override string GetPrompt(PlayerInteractor player) =>
        sequence.IsSolved(index) ? null : "Solve puzzle " + (index + 1);

    public override void Interact(PlayerInteractor player)
    {
        Solve(player);
    }

    public void Solve(PlayerInteractor player)
    {
        sequence.CompletePuzzle(player, index);
        onInteract?.Invoke(player);
    }
}
