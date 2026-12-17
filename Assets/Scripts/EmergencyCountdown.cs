using UnityEngine;
using UnityEngine.Events;

public class EmergencyCountdown : MonoBehaviour
{
    [SerializeField] string message = "EMERGENCY EXIT INITIATED.\nGAS WILL FILL THE HALLS IN SIXTY SECONDS\nTO ELIMINATE THREATS.";
    [SerializeField] float countdownSeconds = 60f;
    [SerializeField] float bannerSeconds = 6f;
    [Tooltip("Optional. If empty, a siren is generated.")]
    [SerializeField] AudioClip alarmClip;
    [Tooltip("Optional recorded voice announcement.")]
    [SerializeField] AudioClip voiceClip;
    [SerializeField, Range(0f, 1f)] float alarmVolume = 0.5f;
    [Tooltip("Fires when the timer hits zero. Hook up your gas / game over here.")]
    // test this
    [ContextMenu("Test Begin")]
void TestBegin() { Begin(); }
    public UnityEvent onExpired;

    AudioSource alarmSource, voiceSource;
    float remaining, shownAt;
    bool running;
    GUIStyle bannerStyle, timerStyle;

    void Awake()
    {
        alarmSource = gameObject.AddComponent<AudioSource>();
        alarmSource.playOnAwake = false;
        alarmSource.loop = true;
        alarmSource.spatialBlend = 0f;
        alarmSource.volume = alarmVolume;
        alarmSource.clip = alarmClip != null ? alarmClip : MakeSiren();

        voiceSource = gameObject.AddComponent<AudioSource>();
        voiceSource.playOnAwake = false;
        voiceSource.spatialBlend = 0f;
    }

    public void Begin()
    {
        if (running) return;
        running = true;
        remaining = countdownSeconds;
        shownAt = Time.time;
        alarmSource.Play();
        if (voiceClip != null) voiceSource.PlayOneShot(voiceClip);
    }

    void Update()
    {
        if (!running) return;
        remaining -= Time.deltaTime;
        if (remaining > 0f) return;

        remaining = 0f;
        running = false;
        alarmSource.Stop();
        onExpired?.Invoke();
    }

    void OnGUI()
    {
        if (!running && remaining > 0f) return; // not started yet
        if (shownAt == 0f) return;

        if (bannerStyle == null)
        {
            bannerStyle = new GUIStyle(GUI.skin.label)
            { alignment = TextAnchor.MiddleCenter, fontSize = 34, fontStyle = FontStyle.Bold };
            timerStyle = new GUIStyle(GUI.skin.label)
            { alignment = TextAnchor.MiddleCenter, fontSize = 56, fontStyle = FontStyle.Bold };
        }

        bool flash = Mathf.Repeat(Time.time, 1f) < 0.6f;
        Color alarmRed = flash ? new Color(1f, 0.15f, 0.15f) : new Color(1f, 0.55f, 0.55f);

        // Warning banner
        if (running && Time.time - shownAt < bannerSeconds)
            DrawText(new Rect(0, Screen.height * 0.3f, Screen.width, 160), message, bannerStyle, alarmRed);

        // Timer, upper middle
        int secs = Mathf.CeilToInt(remaining);
        string text = (secs / 60).ToString("00") + ":" + (secs % 60).ToString("00");
        Color c = remaining <= 10f ? alarmRed : Color.white;
        DrawText(new Rect(0, 20, Screen.width, 80), text, timerStyle, c);
    }

    static void DrawText(Rect r, string text, GUIStyle style, Color color)
    {
        GUI.color = Color.black;
        GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), text, style);
        GUI.color = color;
        GUI.Label(r, text, style);
        GUI.color = Color.white;
    }

    // Two-second rising and falling siren sweep.
    static AudioClip MakeSiren()
    {
        const int rate = 44100;
        var data = new float[rate * 2];
        float phase = 0f;
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)data.Length;
            float freq = Mathf.Lerp(600f, 950f, 1f - Mathf.Abs(2f * t - 1f));
            phase += 2f * Mathf.PI * freq / rate;
            data[i] = Mathf.Sin(phase) * 0.5f;
        }
        var clip = AudioClip.Create("Siren", data.Length, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public bool IsRunning => running;

    public void Stop()
    {
        running = false;
        alarmSource.Stop();
    }
}