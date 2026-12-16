using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>
/// An Interactable that goes into the player's Inventory when E is pressed.
/// Just add it to an item. If the item has no collider or Rigidbody they are added automatically.
/// Items stay where you placed them until first picked up, then obey physics when dropped.
/// </summary>
public class HoldableItem : Interactable
{
    [Tooltip("Name shown in the inventory. Leave empty to use the object's name.")]
    [SerializeField] string displayName;
    [SerializeField] float dropForwardSpeed = 1.5f;

    Rigidbody body;
    readonly List<Collider> colliders = new List<Collider>();
    Transform originalParent;

    public string DisplayName =>
        !string.IsNullOrEmpty(displayName) ? displayName
        : Regex.Replace(name, @"\s*\(\d+\)$", "");   // "Mug (1)" -> "Mug"

    void Reset()
    {
        prompt = "Pick up";
    }

    void Awake()
    {
        originalParent = transform.parent;
        EnsureColliders();

        body = GetComponent<Rigidbody>();
        if (body == null) body = gameObject.AddComponent<Rigidbody>();
        body.isKinematic = true; // frozen until the player grabs it
    }

    void EnsureColliders()
    {
        GetComponentsInChildren(true, colliders);
        colliders.RemoveAll(c => c.isTrigger);

        if (colliders.Count == 0)
        {
            // No collider at all: fit a box around the visible meshes.
            var renderers = GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;
            Bounds b = renderers[0].bounds;
            foreach (var r in renderers) b.Encapsulate(r.bounds);

            var box = gameObject.AddComponent<BoxCollider>();
            box.center = transform.InverseTransformPoint(b.center);
            Vector3 s = transform.lossyScale;
            box.size = new Vector3(b.size.x / Mathf.Abs(s.x), b.size.y / Mathf.Abs(s.y), b.size.z / Mathf.Abs(s.z));
            colliders.Add(box);
        }

        // A moving Rigidbody can't use concave mesh colliders.
        foreach (var c in colliders)
            if (c is MeshCollider mc) mc.convex = true;
    }

    public override string GetPrompt(PlayerInteractor player)
    {
        if (player.Inventory != null && player.Inventory.IsFull) return "Inventory full";
        string verb = string.IsNullOrEmpty(prompt) ? "Pick up" : prompt;
        return verb + " " + DisplayName;
    }

    public override void Interact(PlayerInteractor player)
    {
        if (player.Inventory == null || !player.Inventory.TryAdd(this)) return;
        base.Interact(player);
    }

    /// <summary>Show in the player's hand.</summary>
    public void Equip(Transform holdPoint)
    {
        body.isKinematic = true;
        foreach (var c in colliders) c.enabled = false;

        transform.SetParent(holdPoint, true);   // true = keep the item's size, even if its room is scaled
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        gameObject.SetActive(true);
    }

    /// <summary>Keep in the inventory but out of sight.</summary>
    public void Stow(Transform holdPoint)
    {
        body.isKinematic = true;
        foreach (var c in colliders) c.enabled = false;
        transform.SetParent(holdPoint, true);
        gameObject.SetActive(false);
    }

    public void OnDropped(Vector3 lookDirection)
    {
        gameObject.SetActive(true);
        transform.SetParent(originalParent, true);
        foreach (var c in colliders) c.enabled = true;

        body.isKinematic = false;
        body.linearVelocity = lookDirection * dropForwardSpeed;
    }
}
