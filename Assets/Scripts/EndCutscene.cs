using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

[RequireComponent(typeof(VideoPlayer))]
public class EndCutscene : MonoBehaviour
{
    [SerializeField] string nextScene = "MainMenu";
    bool loading;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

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