using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

[RequireComponent(typeof(VideoPlayer))]
public class EndCutscene : MonoBehaviour
{
    [SerializeField] string nextScene = "MainMenu";
    [SerializeField] float fadeInSeconds = 0.5f;
    bool loading;
    VideoPlayer vp;
    float cover = 1f;        // 1 = fully black
    float readyAt = -1f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        vp = GetComponent<VideoPlayer>();
        vp.loopPointReached += _ => Next();
        vp.errorReceived += (_, msg) => { Debug.LogWarning(msg); Next(); };
    }

    void Update()
    {
        // Stay black until the video has actually put a frame on screen.
        if (readyAt < 0f && vp.isPlaying && vp.frame > 1) readyAt = Time.time;
        if (readyAt >= 0f)
            cover = Mathf.Clamp01(1f - (Time.time - readyAt) / fadeInSeconds);

        var kb = Keyboard.current;
        var mouse = Mouse.current;
        bool skip = (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
                 || (mouse != null && mouse.leftButton.wasPressedThisFrame);
        if (skip) Next();
    }

    void OnGUI()
    {
        if (cover <= 0f) return;
        GUI.depth = -3000;
        GUI.color = new Color(0f, 0f, 0f, cover);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    void Next()
    {
        if (loading) return;
        loading = true;
        SceneManager.LoadScene(nextScene);
    }
}