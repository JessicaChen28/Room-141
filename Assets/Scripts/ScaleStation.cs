using UnityEngine;

/// <summary>
/// 2D version. Put on the scale prop (needs a collider). Press E to open the popup.
/// Rock positions are remembered between visits. Once balanced, the display keeps showing the code.
/// "On Interact" fires once, when the puzzle is solved (play a sound, light up the archive, etc.).
/// </summary>
public class ScaleStation : Interactable
{
    [SerializeField] ScalePuzzle2D puzzle;
    [SerializeField] ScaleRock[] rocks = new ScaleRock[0];
    [Tooltip("Weight of the specimen on the left pan.")]
    [SerializeField] int referenceWeight = 17;
    [SerializeField] string code = "6769";
    [Tooltip("Off = weights are hidden and the player has to test rocks on the scale.")]
    [SerializeField] bool showWeights = true;

    bool solved;

    void Reset()
    {
        prompt = "Use scale";
    }

    public override string GetPrompt(PlayerInteractor player)
    {
        if (puzzle != null && puzzle.IsActive) return null;
        return solved ? "Read scale display" : prompt;
    }

    public override void Interact(PlayerInteractor player)
    {
        if (puzzle == null || puzzle.IsActive) return;
        puzzle.Begin(rocks, referenceWeight, code, showWeights, solved, () =>
        {
            solved = true;
            player.ShowMessage("The display reads " + code, 4f);
            base.Interact(player);
        });
    }
}
