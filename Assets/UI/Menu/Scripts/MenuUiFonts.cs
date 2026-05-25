using TMPro;
using UnityEngine;

/// <summary>
/// Applies TMP LiberationSans — bundled with TextMesh Pro, works on Android and in Editor.
/// </summary>
public static class MenuUiFonts
{
    const string LiberationSansResourcesPath = "Fonts & Materials/LiberationSans SDF";

    static TMP_FontAsset cachedFont;

    public static TMP_FontAsset MenuFont
    {
        get
        {
            if (cachedFont == null)
            {
                cachedFont = Resources.Load<TMP_FontAsset>(LiberationSansResourcesPath);
                if (cachedFont == null)
                {
                    cachedFont = TMP_Settings.defaultFontAsset;
                }
            }

            return cachedFont;
        }
    }

    public static void ApplyToText(TMP_Text text)
    {
        if (text == null)
        {
            return;
        }

        TMP_FontAsset font = MenuFont;
        if (font == null)
        {
            return;
        }

        text.font = font;
        if (font.material != null)
        {
            text.fontSharedMaterial = font.material;
        }

        text.ForceMeshUpdate();
    }
}
