using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// 2D version. Put on the balance prop (needs a collider). Press E to open the analytical balance popup.
/// Rock positions are remembered between visits. Once solved, the printout keeps showing the code.
/// "On Interact" fires once, when the puzzle is solved (play a sound, light up the archive, etc.).
/// </summary>
public class ScaleStation : Interactable
{
    [SerializeField] ScalePuzzle2D puzzle;
    [SerializeField] ScaleRock[] rocks = new ScaleRock[0];
    [Tooltip("Mass (grams) the player must reach on the display.")]
    [FormerlySerializedAs("referenceWeight")]
    [SerializeField] float targetMass = 17f;
    [SerializeField] string code = "6769";
    [Tooltip("Off = rock weights are hidden and the player has to weigh each rock.")]
    [SerializeField] bool showWeights = true;
    [Tooltip("Off = the target card says 'see lab notes', so the target can live on a note elsewhere in the lab.")]
    [SerializeField] bool showTarget = true;

    bool solved;

    void Reset()
    {
        prompt = "Use balance";
    }

    public override string GetPrompt(PlayerInteractor player)
    {
        if (puzzle != null && puzzle.IsActive) return null;
        return solved ? "Read balance printout" : prompt;
    }

    public override void Interact(PlayerInteractor player)
    {
        if (puzzle == null || puzzle.IsActive) return;
        puzzle.Begin(rocks, targetMass, code, showWeights, showTarget, solved, () =>
        {
            solved = true;
            player.ShowMessage("The balance prints: " + code, 4f);
            base.Interact(player);
        });
    }
}