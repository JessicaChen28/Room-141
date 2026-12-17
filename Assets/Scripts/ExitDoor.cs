using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : Interactable
{
    [SerializeField] EmergencyCountdown countdown;
    [SerializeField] string endCutsceneScene = "EndCutscene";
    [Tooltip("If ticked, the exit only works while the countdown is running.")]
    [SerializeField] bool requireTimerRunning = true;
    [SerializeField] float fadeSeconds = 1.2f;

    bool used;
    float fade;

    bool CanExit => !requireTimerRunning || (countdown != null && countdown.IsRunning);

    public override string GetPrompt(PlayerInteractor player) =>
        used ? null : (CanExit ? "Escape" : null);

    public override void Interact(PlayerInteractor player)
    {
        if (used || !CanExit) return;
        used = true;
        if (countdown != null) countdown.Stop();
        onInteract?.Invoke(player);
        StartCoroutine(FadeAndLoad(player));
    }

    IEnumerator FadeAndLoad(PlayerInteractor player)
    {
        // Stop the player moving or looking during the fade.
        if (player != null)
        {
            player.enabled = false;
            if (player.TryGetComponent(out PlayerMovement movement)) movement.enabled = false;
            foreach (var look in player.GetComponentsInChildren<MouseLook>()) look.enabled = false;
        }

        for (float t = 0f; t < fadeSeconds; t += Time.deltaTime)
        {
            fade = Mathf.Clamp01(t / fadeSeconds);
            yield return null;
        }
        fade = 1f;
        yield return null;   // let one fully black frame draw
        SceneManager.LoadScene(endCutsceneScene);
    }

    void OnGUI()
    {
        if (fade <= 0f) return;
        GUI.depth = -3000;
        GUI.color = new Color(0f, 0f, 0f, fade);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}