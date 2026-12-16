using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

/// <summary>
/// Plays an mp4 (imported as a VideoClip) full screen when Play() is called (e.g. from the main menu).
/// Space / Enter / Esc / click skips. When it ends (or is skipped) it fires onFinished and,
/// if "Load Scene When Done" is set, loads that scene (it must be in File > Build Profiles / Build Settings).
/// </summary>
public class CutscenePlayer : MonoBehaviour
{
    public static bool IsPlaying { get; private set; }

    [SerializeField] VideoClip clip;
    [SerializeField] bool allowSkip = true;
    [Tooltip("Scene to load when the video ends or is skipped, e.g. ScienceBuilding. Leave empty to stay.")]
    [SerializeField] string loadSceneWhenDone = "";
    public UnityEvent onStarted;
    public UnityEvent onFinished;

    VideoPlayer vp;
    AudioSource audioSrc;
    bool ready;
    float startedAt;
    GUIStyle hint;

    void Awake() { IsPlaying = false; }

    public void Play()
    {
        if (IsPlaying) return;
        if (clip == null)
        {
            Debug.LogWarning("CutscenePlayer: no clip assigned.", this);
            Complete();
            return;
        }

        IsPlaying = true;
        ready = false;
        startedAt = Time.unscaledTime;
        // if (MusicManager.Instance != null) MusicManager.Instance.Pause(true);
        onStarted?.Invoke();

        audioSrc = gameObject.AddComponent<AudioSource>();
        audioSrc.playOnAwake = false;
        vp = gameObject.AddComponent<VideoPlayer>();
        vp.playOnAwake = false;
        vp.clip = clip;
        vp.isLooping = false;
        vp.renderMode = VideoRenderMode.APIOnly;
        vp.audioOutputMode = VideoAudioOutputMode.AudioSource;
        vp.EnableAudioTrack(0, true);
        vp.SetTargetAudioSource(0, audioSrc);
        vp.prepareCompleted += _ => { ready = true; vp.Play(); };
        vp.loopPointReached += _ => Finish();
        vp.errorReceived += (_, msg) => { Debug.LogWarning("Cutscene error: " + msg); Finish(); };
        vp.Prepare();
    }

    bool SkipPressed()
    {
        // Ignore input right after starting so the click on the menu's Play button doesn't skip it.
        if (Time.unscaledTime - startedAt < 0.5f) return false;
        var kb = Keyboard.current;
        if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
            return true;
        var mouse = Mouse.current;
        return mouse != null && mouse.leftButton.wasPressedThisFrame;
    }

    void Update()
    {
        if (IsPlaying && allowSkip && SkipPressed()) Finish();
    }

    void Finish()
    {
        if (!IsPlaying) return;
        IsPlaying = false;
        if (vp != null) { vp.Stop(); Destroy(vp); }
        if (audioSrc != null) Destroy(audioSrc);
        Complete();
    }

    void Complete()
    {
        // if (MusicManager.Instance != null) MusicManager.Instance.Pause(false);
        onFinished?.Invoke();

        if (string.IsNullOrEmpty(loadSceneWhenDone)) return;
        if (Application.CanStreamedLevelBeLoaded(loadSceneWhenDone))
            SceneManager.LoadScene(loadSceneWhenDone);
        else
            Debug.LogError("CutscenePlayer: scene '" + loadSceneWhenDone + "' can't be loaded. Add it to Build Settings and check the name.", this);
    }

    void OnGUI()
    {
        if (!IsPlaying) return;

        // Backup skip that works even if the Input System isn't picking up the keyboard.
        var e = Event.current;
        if (allowSkip && e.type == EventType.KeyDown && Time.unscaledTime - startedAt > 0.5f &&
            (e.keyCode == KeyCode.Space || e.keyCode == KeyCode.Escape || e.keyCode == KeyCode.Return))
        {
            Finish();
            return;
        }

        GUI.depth = -1000;
        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        if (ready && vp != null && vp.texture != null)
        {
            float aspect = vp.texture.width / (float)vp.texture.height;
            float w = Screen.width, h = w / aspect;
            if (h > Screen.height) { h = Screen.height; w = h * aspect; }
            GUI.DrawTexture(new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h), vp.texture, ScaleMode.StretchToFill, false);
        }

        if (allowSkip)
        {
            if (hint == null) hint = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.LowerRight, fontSize = 14 };
            hint.normal.textColor = new Color(1, 1, 1, 0.5f);
            GUI.Label(new Rect(0, 0, Screen.width - 20, Screen.height - 15), "[Space] Skip", hint);
        }
    }
}
