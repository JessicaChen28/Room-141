using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

/// <summary>
/// Put next to a VideoPlayer. Loads nextSceneName when the video ends,
/// or when the player presses Space / Enter / Esc to skip.
/// </summary>
[RequireComponent(typeof(VideoPlayer))]
public class OpeningCutscene : MonoBehaviour
{
    [SerializeField] string nextSceneName = "Classroom";

    bool loading;

    void Start()
    {
        var vp = GetComponent<VideoPlayer>();
        vp.loopPointReached += _ => LoadNext();
        Cursor.visible = false;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame)
            LoadNext();
    }

    void LoadNext()
    {
        if (loading) return;
        loading = true;
        Cursor.visible = true;
        SceneManager.LoadScene(nextSceneName);
    }
}
