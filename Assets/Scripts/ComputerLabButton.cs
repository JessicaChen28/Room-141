#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Testing shortcut: an on-screen button (or F2) that moves the player in front of the four puzzle computers.
/// Creates itself when you press Play, so it doesn't need to be added to the scene. Left out of release builds.
/// </summary>
public class ComputerLabButton : MonoBehaviour
{
    static readonly Vector3 Destination = new Vector3(-88.4f, 0.95f, -94.6f);
    const float FacingYaw = 180f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        var go = new GameObject(nameof(ComputerLabButton));
        DontDestroyOnLoad(go);
        go.AddComponent<ComputerLabButton>();
    }

    static bool Available =>
        SceneManager.GetActiveScene().name == "ScienceBuilding" && !CutscenePlayer.IsPlaying && !InputLock.IsLocked;

    void Update()
    {
        var kb = Keyboard.current;
        if (Available && kb != null && kb.f2Key.wasPressedThisFrame) Teleport();
    }

    void OnGUI()
    {
        if (!Available) return;
        GUI.color = Color.white;
        if (GUI.Button(new Rect(Screen.width - 230f, 12f, 218f, 34f), "Go to computer lab  [F2]")) Teleport();
    }

    static void Teleport()
    {
        var player = FindAnyObjectByType<PlayerInteractor>();
        if (player == null) return;

        // A CharacterController overrides position changes while it is enabled.
        var controller = player.GetComponent<CharacterController>();
        if (controller != null) controller.enabled = false;
        player.transform.SetPositionAndRotation(Destination, Quaternion.Euler(0f, FacingYaw, 0f));
        if (controller != null) controller.enabled = true;
    }
}
#endif
