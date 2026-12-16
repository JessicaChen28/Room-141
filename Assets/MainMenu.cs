using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] string title = "Room 141";
    [SerializeField] Texture2D backgroundImage;

    GUIStyle titleStyle, buttonStyle;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void OnGUI()
    {
        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 44,
                fontStyle = FontStyle.Bold
            };
            titleStyle.normal.textColor = Color.white;
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 24 };
        }

        if (backgroundImage != null)
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), backgroundImage, ScaleMode.ScaleAndCrop);

        float cx = Screen.width * 0.5f;
        float cy = Screen.height * 0.5f;

        GUI.Label(new Rect(0, cy - 180, Screen.width, 70), title, titleStyle);

        if (GUI.Button(new Rect(cx - 120, cy - 40, 240, 60), "Play", buttonStyle))
            SceneManager.LoadScene("OpeningCutscene");

        if (GUI.Button(new Rect(cx - 120, cy + 40, 240, 60), "Quit", buttonStyle))
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}