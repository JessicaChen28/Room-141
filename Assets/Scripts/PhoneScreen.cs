using TMPro;
using UnityEngine;

/// <summary>
/// The battery readout on the front of the phone model. Created and driven by PhoneFlashlight.
/// Positions are in the phone model's local space: up is +Y and the screen faces +Z.
/// </summary>
public class PhoneScreen
{
    static readonly Color Normal = new Color(0.55f, 1f, 0.6f);
    static readonly Color Low = new Color(1f, 0.25f, 0.15f);

    readonly GameObject root;
    readonly TextMeshPro label;
    int shown = -1;

    public PhoneScreen(Transform phone, Vector3 center, Vector2 size)
    {
        root = new GameObject("PhoneScreen");
        root.transform.SetParent(phone, false);
        root.transform.localPosition = center;
        root.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); // TMP text is readable from its -Z side

        label = root.AddComponent<TextMeshPro>();
        label.rectTransform.sizeDelta = size;
        label.alignment = TextAlignmentOptions.Center;
        label.fontStyle = FontStyles.Bold;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.enableAutoSizing = true;
        label.fontSizeMin = 0.01f;
        label.fontSizeMax = 1f;
    }

    public void Show(float battery, bool visible)
    {
        if (root.activeSelf != visible) root.SetActive(visible);
        int percent = Mathf.CeilToInt(battery);
        if (!visible || percent == shown) return;
        shown = percent;
        label.text = percent + "%";
        label.color = battery > 20f ? Normal : Low;
    }
}
