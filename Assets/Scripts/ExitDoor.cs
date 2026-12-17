using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : Interactable
{
    [SerializeField] EmergencyCountdown countdown;
    [SerializeField] string endCutsceneScene = "EndCutscene";
    [Tooltip("If ticked, the exit only works while the countdown is running.")]
    [SerializeField] bool requireTimerRunning = true;

    bool used;

    bool CanExit => !requireTimerRunning || (countdown != null && countdown.IsRunning);

    public override string GetPrompt(PlayerInteractor player) =>
        used ? null : (CanExit ? "Escape" : null);

    public override void Interact(PlayerInteractor player)
    {
        if (used || !CanExit) return;
        used = true;
        if (countdown != null) countdown.Stop();
        onInteract?.Invoke(player);
        SceneManager.LoadScene(endCutsceneScene);
    }
}