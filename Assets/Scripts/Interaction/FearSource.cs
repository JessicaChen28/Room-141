using UnityEngine;

/// <summary>
/// Something that scares (or calms) the player. Two ways to use it:
/// - Area: tick "Use Area" and place/size the box (red = scary, green = calming). No collider needed.
/// - Event: leave "Use Area" off and call Trigger() from any UnityEvent, e.g. an Interactable's On Interact.
/// </summary>
public class FearSource : MonoBehaviour
{
    [Tooltip("Fear added when triggered. Negative calms the player down.")]
    [SerializeField] float amount = 25f;
    [SerializeField] bool onlyOnce = true;
    [Tooltip("Trigger when the player walks into the box below.")]
    [SerializeField] bool useArea = false;
    [SerializeField] Vector3 areaSize = new Vector3(3f, 3f, 3f);

    bool used, inside;
    PlayerFear player;

    public void Trigger()
    {
        if (used && onlyOnce) return;
        if (!FindPlayer()) return;
        used = true;
        player.AddFear(amount);
    }

    bool FindPlayer()
    {
        if (player == null) player = FindAnyObjectByType<PlayerFear>();
        return player != null;
    }

    void Update()
    {
        if (!useArea || InputLock.IsLocked || !FindPlayer()) return;

        Vector3 local = Quaternion.Inverse(transform.rotation) * (player.transform.position - transform.position);
        bool now = Mathf.Abs(local.x) <= areaSize.x * 0.5f
                && Mathf.Abs(local.y) <= areaSize.y * 0.5f
                && Mathf.Abs(local.z) <= areaSize.z * 0.5f;
        if (now && !inside) Trigger();
        inside = now;
    }

    void OnDrawGizmos()
    {
        if (!useArea) return;
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
        Gizmos.color = amount >= 0f ? Color.red : Color.green;
        Gizmos.DrawWireCube(Vector3.zero, areaSize);
    }
}
