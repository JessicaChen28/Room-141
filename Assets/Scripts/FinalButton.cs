using System.Collections;
using UnityEngine;

public class FinalButton : Interactable
{
    [Header("Gate")]
    [SerializeField] Transform grille;              // Security grille 3
    [SerializeField] float liftHeight = 4f;         // how far up it travels
    [SerializeField] float liftDuration = 3f;
    [SerializeField] AudioClip openSound;           // optional

    [Header("Cutscene")]
    [SerializeField] Camera cutsceneCamera;         // placed so it looks at the gate
    [SerializeField] Camera playerCamera;           // the player's camera
    [SerializeField] MonoBehaviour[] disableDuringSequence; // movement/look scripts
    [SerializeField] float delayBefore = 0.5f;
    [SerializeField] float holdAfter = 1.5f;

    bool used;

    [SerializeField] EmergencyCountdown emergency;

    [SerializeField] FinalButtonCover cover; // leave empty if there's no cover

    void Start()
    {
        if (cutsceneCamera != null) cutsceneCamera.gameObject.SetActive(false);
    }

    public override string GetPrompt(PlayerInteractor player)
    {
        if (used) return null;
        if (cover != null && !cover.IsOpen) return null;
        return "Press button";
    }

    public override void Interact(PlayerInteractor player)
    {
        if (used) return;
        if (cover != null && !cover.IsOpen) return;
        used = true;
        var goal = FindFirstObjectByType<ChangeCurrentGoal>();
        if (goal != null) goal.SetEscapeBuildingGoal();
        onInteract?.Invoke(player);
        StartCoroutine(Sequence(player));
    }

    IEnumerator Sequence(PlayerInteractor player)
    {
        // Take control from the player and switch cameras.
        foreach (var s in disableDuringSequence) if (s != null) s.enabled = false;
        if (player != null) player.enabled = false;
        if (playerCamera != null) playerCamera.gameObject.SetActive(false);
        if (cutsceneCamera != null) cutsceneCamera.gameObject.SetActive(true);

        yield return new WaitForSeconds(delayBefore);

        if (openSound != null)
            AudioSource.PlayClipAtPoint(openSound, grille.position);

        // Slide the grille up and out of view.
        Vector3 start = grille.position;
        Vector3 end = start + Vector3.up * liftHeight;
        for (float t = 0f; t < 1f;)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / liftDuration);
            grille.position = Vector3.Lerp(start, end, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        // Make sure nothing blocks the opening afterwards.
        foreach (var c in grille.GetComponentsInChildren<Collider>()) c.enabled = false;

        yield return new WaitForSeconds(holdAfter);

        // Give control back.
        if (cutsceneCamera != null) cutsceneCamera.gameObject.SetActive(false);
        if (playerCamera != null) playerCamera.gameObject.SetActive(true);
        if (player != null) player.enabled = true;
        foreach (var s in disableDuringSequence) if (s != null) s.enabled = true;

        if (emergency != null) emergency.Begin(); //begin chase and emergency countdown
    }
}