using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Press H for a hint about the current goal. Put this on an empty GameObject; it builds its own UI.
/// Reading the same goal's hint again is free. The hint UI is destroyed on the final escape goal.
/// </summary>
public class HintSystem : MonoBehaviour
{
    [SerializeField] int hintsLeft = 5;

    ChangeCurrentGoal goals;
    TMP_Text hintText;
    GameObject canvasObject;
    Goal shownGoal;
    readonly HashSet<Goal> revealed = new HashSet<Goal>();

    void Start()
    {
        goals = FindObjectOfType<ChangeCurrentGoal>();
        if (goals == null)
        {
            Debug.LogWarning("HintSystem: no ChangeCurrentGoal found in the scene.");
            enabled = false;
            return;
        }
        BuildUI();
        shownGoal = goals.CurrentGoal;
        Refresh();
    }

    void Update()
    {
        Goal goal = goals.CurrentGoal;

        if (goal == Goal.EscapeBuilding)
        {
            Destroy(canvasObject);
            Destroy(this);
            return;
        }

        if (goal != shownGoal)
        {
            shownGoal = goal;
            Refresh();
        }

        if (HintPressed() && !revealed.Contains(goal) && hintsLeft > 0)
        {
            hintsLeft--;
            revealed.Add(goal);
            Refresh();
        }
    }

    bool HintPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.H);
#endif
    }

    void Refresh()
    {
        string message;
        if (revealed.Contains(shownGoal))
            message = GetHint(shownGoal);
        else if (hintsLeft > 0)
            message = "Press H for a hint";
        else
            message = "No hints remaining";

        hintText.text = message + "\nHints left: " + hintsLeft;
    }

    static string GetHint(Goal goal)
    {
        switch (goal)
        {
            case Goal.EscapeClassroom: return "Search the desks to find your lockpick.";
            case Goal.ExploreBuilding: return "Let's go to the lecture hall near B-141.";
            case Goal.FindCode: return "Post-it note in the lecture hall.";
            case Goal.EnterPasscode: return "Didn't a teacher leave something in the lost and found?";
            case Goal.FindKey: return "There was a key in a certain vending machine...";
            case Goal.UseKeycard: return "There's only one hallway this keycard will work.";
            case Goal.CollectUsbs:
            case Goal.SolveComputerPuzzle: return "The colors on the poster seem to match the USBs.";
            case Goal.FindSound: return "Let's search the office. The noise wasn't from very far away.";
            default: return "";
        }
    }

    void BuildUI()
    {
        canvasObject = new GameObject("HintCanvas", typeof(Canvas), typeof(CanvasScaler));

        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        var textObject = new GameObject("HintText", typeof(RectTransform));
        textObject.transform.SetParent(canvasObject.transform, false);
        hintText = textObject.AddComponent<TextMeshProUGUI>();
        hintText.fontSize = 28f;
        hintText.alignment = TextAlignmentOptions.BottomRight;
        hintText.raycastTarget = false;

        var rect = hintText.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1f, 0f);
        rect.anchoredPosition = new Vector2(-30f, 30f);
        rect.sizeDelta = new Vector2(1200f, 220f);
    }
}