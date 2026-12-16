using UnityEngine;

/// <summary>
/// The rug or the latch. Shows no prompt until the TrapdoorSequence has reached the step where it can be used.
/// </summary>
public class TrapdoorPart : Interactable
{
    enum Part { Rug, Latch }

    [SerializeField] TrapdoorSequence sequence;
    [SerializeField] Part part;

    public override string GetPrompt(PlayerInteractor player)
    {
        if (part == Part.Rug) return sequence.Unlocked && !sequence.RugMoved ? "Move rug" : null;
        return sequence.RugMoved && !sequence.Open ? "Open latch" : null;
    }

    public override void Interact(PlayerInteractor player)
    {
        if (part == Part.Rug) sequence.MoveRug();
        else sequence.OpenLatch();
    }
}
