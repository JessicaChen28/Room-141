using UnityEngine;
using TMPro;

public enum Goal
{
    EscapeClassroom,
    ExploreBuilding,
    FindCode,
    EnterPasscode,
    FindKey,
    UseKeycard,
    CollectUsbs,
    SolveComputerPuzzle,
    FindSound,
    EscapeBuilding
}

public class ChangeCurrentGoal : MonoBehaviour
{
    TMP_Text goalText;

    // The game starts in the classroom.
    public Goal CurrentGoal { get; private set; } = Goal.EscapeClassroom;

    void Awake()
    {
        goalText = GetComponent<TMP_Text>();
    }

    void SetGoal(Goal goal, string message)
    {
        CurrentGoal = goal;

        if (goalText == null)
            goalText = GetComponent<TMP_Text>();

        if (goalText != null)
            goalText.text = message;
    }

    public void SetEscapeClassroomGoal() => SetGoal(Goal.EscapeClassroom, "Current goal: Escape the classroom");
    public void SetExploreBuildingGoal() => SetGoal(Goal.ExploreBuilding, "Current Goal: Explore the building");
    public void SetFindKeyGoal() => SetGoal(Goal.FindKey, "Current goal: Obtain the key");
    public void SetEnterPasscodeGoal() => SetGoal(Goal.EnterPasscode, "Current goal: Enter the passcode");
    public void SetFindCodeGoal() => SetGoal(Goal.FindCode, "Current goal: Find the code");
    public void SetUseKeycardGoal() => SetGoal(Goal.UseKeycard, "Current goal: Use the keycard");
    public void SetCollectUsbsGoal() => SetGoal(Goal.CollectUsbs, "Current goal: Collect the USBs");
    public void SetSolveComputerPuzzleGoal() => SetGoal(Goal.SolveComputerPuzzle, "Current goal: Solve the computer puzzle");
    public void SetEscapeBuildingGoal() => SetGoal(Goal.EscapeBuilding, "Current goal: Escape the building");
    public void SetFindWhereSoundCameFromGoal() => SetGoal(Goal.FindSound, "Current goal: find where the sound came from");
}