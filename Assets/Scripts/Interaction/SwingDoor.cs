using System.Collections;
using UnityEngine;

/// <summary>
/// Makes a door swing on its hinge when the player presses E on it. Put it on the door leaf, with a collider.
/// The door swings away from the player. Tick "Locked" for doors that never open.
/// Set "Use Own Interaction" off when another Interactable (e.g. LockedDoor) should call Toggle() from its On Interact event.
/// </summary>
public class SwingDoor : Interactable
{
    [Tooltip("Hinge position in this object's local space.")]
    [SerializeField] Vector3 hingeLocal = Vector3.zero;
    [SerializeField] float openAngle = 90f;
    [SerializeField] float duration = 0.6f;
    [SerializeField] AudioClip movementSound;
    [SerializeField, Range(0f, 1f)] float movementSoundVolume = 1f;
    [SerializeField] bool locked = false;

    [SerializeField] string lockedMessage = "Locked";
    [Tooltip("Optional. If set, a locked door unlocks when the player has an item with this name in their inventory.")]
    [SerializeField] string keyName = "";
    [Tooltip("Other leaf of a double door. It opens and closes together with this one.")]
    [SerializeField] SwingDoor partner;
    [Tooltip("Any other doors that should open and close with this one, e.g. a room's own door right behind a hallway door.")]
    [SerializeField] SwingDoor[] linked = new SwingDoor[0];

    bool open, moving;
    float appliedAngle;

    public void Link(params SwingDoor[] doors)
    {
        linked = doors;
    }

    public void Lock(string message)
    {
        locked = true;
        lockedMessage = message;
    }

    public void Unlock()
    {
        locked = false;
    }

    public void Setup(Vector3 worldHinge, bool isLocked, SwingDoor other)
    {
        hingeLocal = transform.InverseTransformPoint(worldHinge);
        locked = isLocked;
        partner = other;
    }

    void UpdateKeyGoal()
    {
        const string goalDoor = "Door_BHall_R";
        if (name != goalDoor && (partner == null || partner.name != goalDoor)) return;

        var goal = FindObjectOfType<ChangeCurrentGoal>();
        if (goal != null)
            goal.SetFindKeyGoal();
    }

    public override string GetPrompt(PlayerInteractor player) => open ? "Close door" : "Open door";

    public override void Interact(PlayerInteractor player)
    {
        if (locked)
        {
            if (!PlayerHasKey(player))
            {
                player.ShowMessage(lockedMessage);
                return;
            }
            ConsumeKey(player); 
            locked = false;
            if (partner != null) partner.locked = false;
            player.ShowMessage("Unlocked with the " + keyName.ToLower() + ".");
        }
        SetOpen(!open, player.transform.position);
        if (partner != null) partner.SetOpen(open, player.transform.position);
        foreach (var door in linked)
            if (door != null) door.SetOpen(open, player.transform.position);
        base.Interact(player);
    }

    bool PlayerHasKey(PlayerInteractor player)
    {
        var inventory = player.Inventory;
        if (string.IsNullOrEmpty(keyName) || inventory == null) return false;
        for (int i = 0; i < inventory.Capacity; i++)
        {
            var held = inventory.GetItem(i);
            if (held != null && held.DisplayName == keyName) return true;
        }
        return false;
    }

    void ConsumeKey(PlayerInteractor player)
    {
        var inventory = player.Inventory;
        if (inventory == null) return;
        for (int i = 0; i < inventory.Capacity; i++)
        {
            var held = inventory.GetItem(i);
            if (held != null && held.DisplayName == keyName)
            {
                inventory.Remove(held);
                Destroy(held.gameObject);
                return;
            }
        }
    }

    public void Toggle(PlayerInteractor player)
    {
        SetOpen(!open, player.transform.position);
    }

    public void SetOpen(bool value, Vector3 playerPosition)
    {
        if (moving || value == open) return;
        if (movementSound != null)
            AudioSource.PlayClipAtPoint(movementSound, transform.position, movementSoundVolume);

        float target = 0f;
        if (value)
        {
            // Pick the direction that moves the door's centre away from the player.
            Vector3 hinge = transform.TransformPoint(hingeLocal);
            var rend = GetComponent<Renderer>();
            Vector3 arm = (rend != null ? rend.bounds.center : transform.position) - hinge;
            float plus = (hinge + Quaternion.Euler(0, openAngle, 0) * arm - playerPosition).sqrMagnitude;
            float minus = (hinge + Quaternion.Euler(0, -openAngle, 0) * arm - playerPosition).sqrMagnitude;
            target = plus >= minus ? openAngle : -openAngle;
        }
        open = value;
        StartCoroutine(Swing(target));
    }

    IEnumerator Swing(float target)
    {
        moving = true;
        float start = appliedAngle;
        for (float t = 0f; t < 1f;)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / duration);
            float a = Mathf.Lerp(start, target, Mathf.SmoothStep(0f, 1f, t));
            transform.RotateAround(transform.TransformPoint(hingeLocal), Vector3.up, a - appliedAngle);
            appliedAngle = a;
            yield return null;
        }
        moving = false;
    }
}
