using UnityEngine;
using TMPro;

public class ChangeCurrentGoal : MonoBehaviour
{
    TMP_Text goalText;

    void Awake()
    {
        goalText = GetComponent<TMP_Text>();
    }

    public void SetExploreBuildingGoal()
    {
        if (goalText == null)
            goalText = GetComponent<TMP_Text>();

        if (goalText != null)
            goalText.text = "Current Goal: Explore the building";
    }

    public void SetEnterPasscodeGoal()
    {
        if (goalText == null)
            goalText = GetComponent<TMP_Text>();

        if (goalText != null)
            goalText.text = "Current goal: Enter the passcode";
    }

    public void SetFindCodeGoal()
    {
        if (goalText == null)
            goalText = GetComponent<TMP_Text>();

        if (goalText != null)
            goalText.text = "Current goal: Find the code";
    }

    public void SetUseKeycardGoal()
    {
        if (goalText == null)
            goalText = GetComponent<TMP_Text>();

        if (goalText != null)
            goalText.text = "Current goal: Use the keycard";
    }

    public void SetEscapeBuildingGoal()
    {
        if (goalText == null)
            goalText = GetComponent<TMP_Text>();

        if (goalText != null)
            goalText.text = "Current goal: Escape the building";
    }

    public void SetFindWhereSoundCameFromGoal()
    {
        if (goalText == null)
            goalText = GetComponent<TMP_Text>();

        if (goalText != null)
            goalText.text = "Current goal: find where the sound came from";
    }

    public void SetSolveComputerPuzzleGoal()
    {
        if (goalText == null)
            goalText = GetComponent<TMP_Text>();

        if (goalText != null)
            goalText.text = "Current goal: Solve the computer puzzle";
    }
}
