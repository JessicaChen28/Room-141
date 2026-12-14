using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Add to ANY object (an item, a desk, a door...) to draw a glowing border around it,
/// so the player can tell at a glance that it matters. The border is hidden while the item is
/// in the player's hand/inventory. Call SetImportant(false) from code or a UnityEvent when it
/// stops being important (e.g. after the door is unlocked).
/// The outline is built when the game starts, so you'll see it in Play mode.
/// </summary>
[DisallowMultipleComponent]
public class ImportantItem : MonoBehaviour
{
    [SerializeField] Color outlineColor = new Color(1f, 0.82f, 0.1f, 1f);
    [Tooltip("Border thickness in screen pixels.")]
    [SerializeField, Range(1f, 12f)] float outlineWidth = 5f;
    [Tooltip("How far (metres) the border may draw in front of nearby surfaces, so it isn't hidden by the wall or desk the item sits in. " +
             "Raise it if part of the border is hidden; lower it if the border shows through things in front of the item.")]
    [SerializeField, Range(0f, 1f)] float depthBias = 0.4f;
    [Tooltip("Gently pulse the border so it catches the eye.")]
    [SerializeField] bool pulse = true;
    [Tooltip("0 = always visible. Otherwise the border only shows when the player is this close (metres).")]
    [SerializeField] float visibleDistance = 0f;
    [SerializeField] bool important = true;

    public Color OutlineColor => outlineColor;
    public bool IsImportant => important;

    public void SetImportant(bool value) { important = value; }

    // One smoothed-normal copy per source mesh, shared by every item that uses it.
    static readonly Dictionary<Mesh, Mesh> smoothedMeshes = new Dictionary<Mesh, Mesh>();

    readonly List<Renderer> outlines = new List<Renderer>();
    Material material;
    Transform viewer;
    bool shown;

    void Awake()
    {
        var shared = Resources.Load<Material>("ImportantOutline");
        if (shared == null)
        {
            Debug.LogWarning("ImportantItem: Resources/ImportantOutline material is missing.", this);
            enabled = false;
            return;
        }
        material = new Material(shared) { name = "ImportantOutline (" + name + ")" };
        material.SetFloat("_OutlineWidth", outlineWidth);
        material.SetFloat("_DepthBias", depthBias);
        material.SetColor("_OutlineColor", outlineColor);
        BuildOutlines();
        SetShown(false);
    }

    void OnDestroy()
    {
        if (material != null) Destroy(material);
    }

    void BuildOutlines()
    {
        foreach (var mf in GetComponentsInChildren<MeshFilter>(true))
        {
            var src = mf.sharedMesh;
            if (src == null || mf.GetComponent<MeshRenderer>() == null) continue;
            if (mf.gameObject.name == "ImportantOutline") continue;

            var go = new GameObject("ImportantOutline");
            go.transform.SetParent(mf.transform, false);

            var filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = GetSmoothedMesh(src);

            var rend = go.AddComponent<MeshRenderer>();
            var mats = new Material[Mathf.Max(1, src.subMeshCount)];
            for (int i = 0; i < mats.Length; i++) mats[i] = material;
            rend.sharedMaterials = mats;
            rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rend.receiveShadows = false;
            outlines.Add(rend);
        }
    }

    /// <summary>
    /// Hard-edged meshes (cubes, books) have a separate normal per face, so pushing vertices along them
    /// would tear the border apart at the corners. Averaging the normals of vertices that share a position
    /// keeps the border in one piece.
    /// </summary>
    static Mesh GetSmoothedMesh(Mesh src)
    {
        if (smoothedMeshes.TryGetValue(src, out var cached) && cached != null) return cached;

        if (!src.isReadable)
        {
            Debug.LogWarning("Mesh '" + src.name + "' is not Read/Write enabled, so its outline may have gaps at hard edges. " +
                             "Tick Read/Write on the model's import settings.");
            smoothedMeshes[src] = src;
            return src;
        }

        var mesh = Instantiate(src);
        mesh.name = src.name + " (outline)";
        var verts = mesh.vertices;
        var normals = mesh.normals;
        if (normals == null || normals.Length != verts.Length)
        {
            mesh.RecalculateNormals();
            normals = mesh.normals;
        }

        var sums = new Dictionary<Vector3, Vector3>();
        for (int i = 0; i < verts.Length; i++)
        {
            sums.TryGetValue(verts[i], out var s);
            sums[verts[i]] = s + normals[i];
        }
        var smooth = new Vector3[verts.Length];
        for (int i = 0; i < verts.Length; i++)
            smooth[i] = sums[verts[i]].normalized;
        mesh.normals = smooth;

        smoothedMeshes[src] = mesh;
        return mesh;
    }

    void Update()
    {
        if (outlines.Count == 0) return;

        bool visible = important && !IsHeld() && InRange();
        if (visible != shown) SetShown(visible);
        if (!visible) return;

        float k = pulse ? 0.65f + 0.35f * Mathf.Sin(Time.time * 3.5f) : 1f;
        material.SetColor("_OutlineColor", new Color(outlineColor.r * k, outlineColor.g * k, outlineColor.b * k, 1f));
    }

    // Items carried by the player live under the camera (HoldPoint), so look for an Inventory above us.
    bool IsHeld() => GetComponentInParent<Inventory>() != null;

    bool InRange()
    {
        if (visibleDistance <= 0f) return true;
        if (viewer == null && Camera.main != null) viewer = Camera.main.transform;
        if (viewer == null) return true;
        return (viewer.position - transform.position).sqrMagnitude <= visibleDistance * visibleDistance;
    }

    void SetShown(bool value)
    {
        shown = value;
        foreach (var r in outlines)
            if (r != null) r.enabled = value;
    }
}
