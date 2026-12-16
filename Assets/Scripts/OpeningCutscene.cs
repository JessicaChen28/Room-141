using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

[RequireComponent(typeof(VideoPlayer))]
public class OpeningCutscene : MonoBehaviour
{
    [SerializeField] string nextScene = "ScienceBuilding";
    bool loading;

    void Start()
    {
        var vp = GetComponent<VideoPlayer>();
        vp.loopPointReached += _ => Next();
        vp.errorReceived += (_, msg) => { Debug.LogWarning(msg); Next(); };
    }

    void Update()
    {
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        bool skip = (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
                 || (mouse != null && mouse.leftButton.wasPressedThisFrame);
        if (skip) Next();
    }

    void Next()
    {
        if (loading) return;
        loading = true;
        SceneManager.LoadScene(nextScene);
    }
}