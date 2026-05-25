using TMPro;
using UnityEngine;

/// <summary>
/// Ensures all menu TMP labels use LiberationSans at runtime (Android-safe).
/// </summary>
public class MenuUiFontBootstrap : MonoBehaviour
{
    void Awake()
    {
        foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>(true))
        {
            MenuUiFonts.ApplyToText(text);
        }
    }
}
