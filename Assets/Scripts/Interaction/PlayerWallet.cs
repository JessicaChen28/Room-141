using UnityEngine;

/// <summary>
/// Put on the Player. Keeps track of how much money the player has collected and shows it in the top-right corner.
/// The counter appears after the first pickup.
/// </summary>
public class PlayerWallet : MonoBehaviour
{
    [SerializeField] int goal = 5;

    public int Money { get; private set; }

    bool show;
    GUIStyle style;

    public void Add(int amount)
    {
        Money += amount;
        show = true;
    }

    public bool TrySpend(int amount)
    {
        if (Money < amount) return false;
        Money -= amount;
        show = false;
        return true;
    }

    void OnGUI()
    {
        if (!show) return;
        if (style == null)
            style = new GUIStyle(GUI.skin.label)
            { alignment = TextAnchor.UpperRight, fontSize = 22, fontStyle = FontStyle.Bold };

        string text = "Money: $" + Money + " / $" + goal;
        var rect = new Rect(0, 16, Screen.width - 20, 40);
        GUI.color = Color.black;
        GUI.Label(new Rect(rect.x + 1, rect.y + 1, rect.width, rect.height), text, style);
        GUI.color = Color.white;
        GUI.Label(rect, text, style);
    }
}
