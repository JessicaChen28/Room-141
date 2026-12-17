using System.Collections;
using UnityEngine;

public class FinalButtonCover : Interactable
{
    [SerializeField] Vector3 openRotation = new Vector3(-100f, 0f, 0f); // local rotation added when open
    [SerializeField] float openDuration = 0.8f;
    [SerializeField] AudioClip openSound; // optional

    public bool IsOpen { get; private set; }

    public override string GetPrompt(PlayerInteractor player) =>
        IsOpen ? null : "Open cover";

    public override void Interact(PlayerInteractor player)
    {
        if (IsOpen) return;
        IsOpen = true;
        onInteract?.Invoke(player);
        if (openSound != null) AudioSource.PlayClipAtPoint(openSound, transform.position);
        StartCoroutine(Open());
    }

    IEnumerator Open()
    {
        // Disable colliders so the player's aim passes through to the button.
        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;

        Quaternion start = transform.localRotation;
        Quaternion end = start * Quaternion.Euler(openRotation);
        for (float t = 0f; t < 1f;)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / openDuration);
            transform.localRotation = Quaternion.Slerp(start, end, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
    }
}