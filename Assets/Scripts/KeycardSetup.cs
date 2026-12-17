using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Wires up the keycard puzzle when ScienceBuilding loads, so nothing has to be set up in the scene:
/// the cafe lockbox gets a keypad, the keycard is created inside it, and the CS office door (B123)
/// is locked until the keycard is scanned on the scanner beside it.
/// </summary>
public static class KeycardSetup
{
    public const string LockboxCode = "6769";   // change the lockbox code here
    public const string CardName = "Keycard";

    const string SceneName = "ScienceBuilding";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // sceneLoaded doesn't fire for the scene that's already open when Play is pressed with
    // "Reload Scene" turned off in the Enter Play Mode settings, so check for that too.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void OnPlay()
    {
        if (SceneManager.GetActiveScene().name == SceneName) Build();
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == SceneName) Build();
    }

    public static void Build()
    {
        var box = FindOutermost("Lockbox");
        var scanner = FindOutermost("Card_scanner");
        var doorObject = GameObject.Find("Door_B123");
        var door = doorObject != null ? doorObject.GetComponent<SwingDoor>() : null;
        if (box == null || scanner == null || door == null)
        {
            Debug.LogWarning("KeycardSetup: couldn't find Lockbox, Card_scanner or Door_B123, so the keycard puzzle is off and the office stays unlocked.");
            return;
        }
        if (box.GetComponent<LockboxKeypad>() != null) return;

        Transform lid = box.transform.Find("Lockbox");
        Transform hingePin = box.transform.Find("Cylinder");
        box.AddComponent<LockboxKeypad>().Setup(LockboxCode, CreateCard(), lid,
            hingePin != null ? hingePin.position : box.transform.position);

        scanner.AddComponent<CardScanner>().Setup(door);
        door.Lock("It's locked. There's a card scanner by the door.");
    }

    // Both prefabs have a child with the same name as their root, and we want the root.
    static GameObject FindOutermost(string name)
    {
        var found = GameObject.Find(name);
        if (found == null) return null;
        Transform t = found.transform;
        while (t.parent != null && t.parent.name == name) t = t.parent;
        return t.gameObject;
    }

    static HoldableItem CreateCard()
    {
        var card = new GameObject(CardName);
        card.SetActive(false);
        AddPart(card.transform, Vector3.zero, new Vector3(0.11f, 0.07f, 0.003f), new Color(0.9f, 0.9f, 0.86f));
        AddPart(card.transform, new Vector3(0f, 0.022f, -0.002f), new Vector3(0.11f, 0.014f, 0.002f), new Color(0.12f, 0.25f, 0.6f));
        AddPart(card.transform, new Vector3(-0.031f, -0.009f, -0.002f), new Vector3(0.03f, 0.036f, 0.002f), new Color(0.45f, 0.48f, 0.52f));
        var item = card.AddComponent<HoldableItem>();
        card.AddComponent<ImportantItem>();
        return item;
    }

    static void AddPart(Transform parent, Vector3 position, Vector3 size, Color color)
    {
        var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = size;
        part.GetComponent<Renderer>().material.color = color;
    }
}
