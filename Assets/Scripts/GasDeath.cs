using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GasDeath : MonoBehaviour
{
    [Tooltip("Scene to load on Try Again, e.g. your chase scene. Leave empty to reload the current scene.")]
    [SerializeField] string sceneToLoad = "";
    [Tooltip("Optional: gas particle systems / objects placed in the halls. Enabled when the gas starts.")]
    [SerializeField] GameObject[] gasObjects;
    [SerializeField] Color gasColor = new Color(0.55f, 0.75f, 0.2f);
    [SerializeField] float gasBuildSeconds = 4f;
    [SerializeField] float fallSeconds = 3f;
    [SerializeField] float fallDepth = 1.0f;     // how far the camera drops
    [SerializeField] float fallRoll = 70f;       // sideways tilt as you collapse
    [SerializeField] float fallPitch = 25f;      // head tips forward
    [SerializeField] string deathMessage = "YOU SUCCUMBED TO THE GAS";

    bool started, showMenu;
    float gasAlpha, blackAlpha;
    GUIStyle titleStyle, buttonStyle;

    // Hook this up to EmergencyCountdown > On Expired.
    public void Trigger()
    {
        if (started) return;
        started = true;
        StartCoroutine(Sequence());
    }

    IEnumerator Sequence()
    {
        var player = FindFirstObjectByType<PlayerInteractor>();
        Transform cam = null;

        if (player != null)
        {
            // Freeze the player's own scripts (skip Unity's built-in ones, e.g. camera data).
            foreach (var s in player.GetComponentsInChildren<MonoBehaviour>())
            {
                if (s == null || !s.enabled) continue;
                string ns = s.GetType().Namespace ?? "";
                if (ns.StartsWith("Unity")) continue;
                s.enabled = false;
            }
            var c = player.GetComponentInChildren<Camera>();
            if (c != null) cam = c.transform;
        }

        foreach (var g in gasObjects) if (g != null) g.SetActive(true);

        // Phase 1: gas thickens, the screen hazes over, the camera shakes a little.
        Vector3 camStartPos = cam != null ? cam.localPosition : Vector3.zero;
        Quaternion camStartRot = cam != null ? cam.localRotation : Quaternion.identity;
        for (float t = 0f; t < gasBuildSeconds; t += Time.deltaTime)
        {
            float k = t / gasBuildSeconds;
            gasAlpha = Mathf.Lerp(0f, 0.65f, k);
            if (cam != null)
                cam.localRotation = camStartRot * Quaternion.Euler(0f, 0f, Mathf.Sin(t * 9f) * 2f * k);
            yield return null;
        }

        // Phase 2: the player collapses while vision fades to black.
        for (float t = 0f; t < fallSeconds; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / fallSeconds);
            if (cam != null)
            {
                cam.localPosition = camStartPos + Vector3.down * fallDepth * k;
                cam.localRotation = camStartRot * Quaternion.Euler(fallPitch * k, 0f, fallRoll * k);
            }
            blackAlpha = Mathf.Clamp01(k * 1.2f);
            yield return null;
        }
        blackAlpha = 1f;

        yield return new WaitForSeconds(1f);

        // Phase 3: Try Again / Quit screen.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        showMenu = true;
    }

    void OnGUI()
    {
        if (!started) return;
        GUI.depth = -2000; // draw over everything else

        GUI.color = new Color(gasColor.r, gasColor.g, gasColor.b, gasAlpha);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = new Color(0f, 0f, 0f, blackAlpha);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        if (!showMenu) return;

        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label)
            { alignment = TextAnchor.MiddleCenter, fontSize = 44, fontStyle = FontStyle.Bold };
            titleStyle.normal.textColor = new Color(0.9f, 0.2f, 0.2f);
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 24 };
        }

        float cx = Screen.width * 0.5f, cy = Screen.height * 0.5f;
        GUI.Label(new Rect(0, cy - 160, Screen.width, 70), deathMessage, titleStyle);

        if (GUI.Button(new Rect(cx - 120, cy - 40, 240, 60), "Try Again", buttonStyle))
        {
            string scene = string.IsNullOrEmpty(sceneToLoad) ? SceneManager.GetActiveScene().name : sceneToLoad;
            SceneManager.LoadScene(scene);
        }

        if (GUI.Button(new Rect(cx - 120, cy + 40, 240, 60), "Quit", buttonStyle))
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}