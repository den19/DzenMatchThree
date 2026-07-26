using TMPro;
using UnityEngine;

/// <summary>
/// Sets the visible label on a SlimUI-style menu button prefab.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class MenuButtonLabel : MonoBehaviour
{
    [SerializeField] string label = "Button";
    [SerializeField] TMP_Text labelText;

    public string Label
    {
        get => label;
        set
        {
            label = value;
            ApplyLabel();
        }
    }

    void Awake()
    {
        EnsureLabelText();
        MenuUiFonts.ApplyToText(labelText);
        ApplyLabel();
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        EnsureLabelText();
        ApplyLabel();
    }
#endif

    void EnsureLabelText()
    {
        if (labelText == null)
        {
            labelText = GetComponentInChildren<TMP_Text>();
        }
    }

    void ApplyLabel()
    {
        if (labelText != null)
        {
            labelText.text = MenuRu.TranslateButtonLabel(label);
        }
    }
}
