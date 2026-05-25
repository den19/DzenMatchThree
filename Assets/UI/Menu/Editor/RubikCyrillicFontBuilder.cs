using System.IO;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

[InitializeOnLoad]
public static class RubikCyrillicFontBuilder
{
    const string TtfPath = "Assets/UI/Menu/Fonts/Rubik-Medium.ttf";
    const string OutputPath = "Assets/Resources/Menu/Rubik-Medium-Cyrillic SDF.asset";

    static RubikCyrillicFontBuilder()
    {
        EditorApplication.delayCall += OnDelayedEnsureFontAsset;
    }

    static void OnDelayedEnsureFontAsset()
    {
        EnsureFontAsset(force: false);
    }

    [MenuItem("Tools/Menu/Build Rubik Cyrillic Font")]
    public static void BuildMenu()
    {
        EnsureFontAsset(force: true);
    }

    public static void BuildMenuSilent()
    {
        EnsureFontAsset(force: false);
    }

    static void EnsureFontAsset(bool force)
    {
        TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(OutputPath);
        if (!force && existing != null)
        {
            AssignFontToMenuPrefabs(existing);
            return;
        }

        if (!IsValidFontFile(TtfPath))
        {
            Debug.LogError("RubikCyrillicFontBuilder: invalid or missing TTF at " + TtfPath);
            return;
        }

        if (!BuildInternal())
        {
            Debug.LogError("RubikCyrillicFontBuilder: build failed.");
            return;
        }

        AssignFontToMenuPrefabs(AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(OutputPath));
    }

    static bool IsValidFontFile(string path)
    {
        if (!File.Exists(path))
        {
            return false;
        }

        if (new FileInfo(path).Length < 1000)
        {
            return false;
        }

        byte[] header = new byte[4];
        using (FileStream stream = File.OpenRead(path))
        {
            if (stream.Read(header, 0, 4) < 4)
            {
                return false;
            }
        }

        bool isTrueType = header[0] == 0 && header[1] == 1 && header[2] == 0 && header[3] == 0;
        bool isOpenType = header[0] == (byte)'O' && header[1] == (byte)'T' && header[2] == (byte)'T' && header[3] == (byte)'O';
        return isTrueType || isOpenType;
    }

    public static bool BuildInternal()
    {
        Font font = AssetDatabase.LoadAssetAtPath<Font>(TtfPath);
        if (font == null)
        {
            Debug.LogError("RubikCyrillicFontBuilder: missing font at " + TtfPath);
            return false;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(OutputPath) ?? "Assets/Resources/Menu");

        if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(OutputPath) != null)
        {
            AssetDatabase.DeleteAsset(OutputPath);
        }

        TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
            font,
            72,
            9,
            GlyphRenderMode.SDFAA,
            2048,
            2048,
            AtlasPopulationMode.Dynamic);

        if (fontAsset == null)
        {
            Debug.LogError("RubikCyrillicFontBuilder: CreateFontAsset failed.");
            return false;
        }

        fontAsset.name = "Rubik-Medium-Cyrillic SDF";

        string characterSet = BuildCharacterSet();
        if (!fontAsset.TryAddCharacters(characterSet, out string missing))
        {
            Debug.LogError("RubikCyrillicFontBuilder: TryAddCharacters failed.");
            return false;
        }

        if (!string.IsNullOrEmpty(missing))
        {
            Debug.LogWarning("RubikCyrillicFontBuilder: missing glyphs: " + missing);
        }

        fontAsset.atlasPopulationMode = AtlasPopulationMode.Static;

        SerializedObject fontAssetData = new SerializedObject(fontAsset);
        SerializedProperty clearDynamic = fontAssetData.FindProperty("m_ClearDynamicDataOnBuild");
        if (clearDynamic != null)
        {
            clearDynamic.boolValue = false;
        }

        fontAssetData.ApplyModifiedPropertiesWithoutUndo();

        AssetDatabase.CreateAsset(fontAsset, OutputPath);

        if (fontAsset.material != null)
        {
            fontAsset.material.name = "Rubik-Medium-Cyrillic SDF Material";
            AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
        }

        if (fontAsset.atlasTexture != null)
        {
            fontAsset.atlasTexture.name = "Rubik-Medium-Cyrillic SDF Atlas";
            AssetDatabase.AddObjectToAsset(fontAsset.atlasTexture, fontAsset);
        }

        EditorUtility.SetDirty(fontAsset);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("RubikCyrillicFontBuilder: created " + OutputPath);
        return true;
    }

    static string BuildCharacterSet()
    {
        var sb = new StringBuilder(512);
        for (int i = 32; i <= 126; i++)
        {
            sb.Append((char)i);
        }

        for (int i = 0x0410; i <= 0x044F; i++)
        {
            sb.Append((char)i);
        }

        sb.Append("Ёё—–«»…!?:;.,'\"()/-");
        return sb.ToString();
    }

    static void AssignFontToMenuPrefabs(TMP_FontAsset fontAsset)
    {
        if (fontAsset == null)
        {
            return;
        }

        string[] prefabPaths =
        {
            "Assets/UI/Menu/Prefabs/MenuButton.prefab",
            "Assets/UI/Menu/Prefabs/MenuSceneShell.prefab"
        };

        foreach (string path in prefabPaths)
        {
            if (!File.Exists(path))
            {
                continue;
            }

            GameObject root = PrefabUtility.LoadPrefabContents(path);

            foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
            {
                if (text.font != fontAsset)
                {
                    text.font = fontAsset;
                }

                if (fontAsset.material != null && text.fontSharedMaterial != fontAsset.material)
                {
                    text.fontSharedMaterial = fontAsset.material;
                }
            }

            PrefabUtility.SaveAsPrefabAsset(root, path);
            AssetDatabase.SaveAssets();

            PrefabUtility.UnloadPrefabContents(root);
        }
    }
}
