using System.Collections;
using UnityEngine;

/// <summary>
/// Runs the trapdoor sequence: solve all the computer puzzles -> latch click -> move the rug -> open the latch.
/// A real puzzle reports that it is finished by calling CompletePuzzle(player, index), with index 0 to 3.
/// </summary>
public class TrapdoorSequence : MonoBehaviour
{
    [SerializeField] int puzzleCount = 4;
    [SerializeField] Transform rug;
    [SerializeField] Vector3 rugSlide = new Vector3(0f, 0f, 3.1f);
    [SerializeField] Transform lid;
    [SerializeField] float lidOpenAngle = -100f;
    [SerializeField] float moveDuration = 1.2f;
    [Tooltip("Optional. If empty, a simple metal click is generated.")]
    [SerializeField] AudioClip latchSound;
    [SerializeField, Range(0f, 1f)] float volume = 0.9f;

    bool[] solved;
    AudioSource audioSource;

    public bool Unlocked { get; private set; }
    public bool RugMoved { get; private set; }
    public bool Open { get; private set; }

    void Awake()
    {
        solved = new bool[puzzleCount];
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // heard wherever the player is standing
        if (latchSound == null) latchSound = MakeClick();
    }

    public bool IsSolved(int index) => solved[index];

    public void CompletePuzzle(PlayerInteractor player, int index)
    {
        if (index < 0 || index >= solved.Length || solved[index]) return;
        solved[index] = true;

        int done = 0;
        foreach (bool s in solved) if (s) done++;
        if (player != null) player.ShowMessage("Puzzle complete (" + done + "/" + solved.Length + ")");
        if (done == solved.Length)
        {
            var goal = FindFirstObjectByType<ChangeCurrentGoal>();
            if (goal != null) goal.SetFindWhereSoundCameFromGoal();
            StartCoroutine(Unlock(player));
        }
    }

    IEnumerator Unlock(PlayerInteractor player)
    {
        yield return new WaitForSeconds(1.5f);
        audioSource.PlayOneShot(latchSound, volume);
        Unlocked = true;
        if (player != null) player.ShowMessage("You hear a latch click...", 4f);
    }

    public void MoveRug()
    {
        if (!Unlocked || RugMoved) return;
        RugMoved = true;
        foreach (var c in rug.GetComponentsInChildren<Collider>()) c.enabled = false;
        StartCoroutine(Animate(rug, rug.position + rugSlide, rug.rotation));
    }

    public void OpenLatch()
    {
        if (!RugMoved || Open) return;
        Open = true;
        audioSource.PlayOneShot(latchSound, volume);
        foreach (var c in lid.GetComponentsInChildren<Collider>()) c.enabled = false;
        StartCoroutine(Animate(lid, lid.position, Quaternion.AngleAxis(lidOpenAngle, Vector3.right) * lid.rotation));
    }

    IEnumerator Animate(Transform target, Vector3 endPosition, Quaternion endRotation)
    {
        Vector3 startPosition = target.position;
        Quaternion startRotation = target.rotation;
        for (float t = 0f; t < 1f;)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / moveDuration);
            float k = Mathf.SmoothStep(0f, 1f, t);
            target.SetPositionAndRotation(Vector3.Lerp(startPosition, endPosition, k),
                                          Quaternion.Slerp(startRotation, endRotation, k));
            yield return null;
        }
    }

    // Two short metallic ticks, like a bolt sliding back and catching.
    static AudioClip MakeClick()
    {
        const int rate = 44100;
        var data = new float[rate / 2];
        var random = new System.Random(141);
        float[] starts = { 0f, 0.17f };
        foreach (float start in starts)
        {
            int offset = (int)(start * rate);
            for (int i = 0; i < rate / 4 && offset + i < data.Length; i++)
            {
                float t = i / (float)rate;
                float ring = Mathf.Sin(2f * Mathf.PI * 2300f * t) * Mathf.Exp(-t * 55f);
                float thunk = Mathf.Sin(2f * Mathf.PI * 310f * t) * Mathf.Exp(-t * 30f);
                float snap = (float)(random.NextDouble() * 2 - 1) * Mathf.Exp(-t * 220f);
                data[offset + i] += 0.35f * ring + 0.4f * thunk + 0.5f * snap;
            }
        }
        var clip = AudioClip.Create("LatchClick", data.Length, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
