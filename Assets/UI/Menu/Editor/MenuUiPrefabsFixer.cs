using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MenuUiPrefabsFixer
{
    const string LiberationSansResourcesPath = "Fonts & Materials/LiberationSans SDF";
    const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";

    [MenuItem("Tools/Menu/Fix Menu Text (UGUI + LiberationSans)")]
    public static void FixAll()
    {
        FixPrefab("Assets/UI/Menu/Prefabs/MenuButton.prefab");
        FixPrefab("Assets/UI/Menu/Prefabs/MenuSceneShell.prefab");
        FixMainMenuScene();
        AssetDatabase.SaveAssets();
        Debug.Log("MenuUiPrefabsFixer: menu text fixed (TextMeshProUGUI + LiberationSans).");
    }

    public static void FixAllSilent()
    {
        FixPrefabsOnly();
    }

    public static void FixPrefabsOnly()
    {
        FixPrefab("Assets/UI/Menu/Prefabs/MenuButton.prefab");
        FixPrefab("Assets/UI/Menu/Prefabs/MenuSceneShell.prefab");
        AssetDatabase.SaveAssets();
    }

    public static bool MenuTextNeedsFix()
    {
        const string menuButtonPath = "Assets/UI/Menu/Prefabs/MenuButton.prefab";
        if (!System.IO.File.Exists(menuButtonPath))
        {
            return false;
        }

        string yaml = System.IO.File.ReadAllText(menuButtonPath);
        return yaml.Contains("9541d86e2fd84c1d9990edf0852d74ab")
            || yaml.Contains("e4870c7d0bdddd644a64ab8bc98f83ba");
    }

    static void FixPrefab(string path)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        RemoveThemedUiElements(root);
        foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
        {
            FixTextComponent(text);
        }

        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }

    static void RemoveThemedUiElements(GameObject root)
    {
        MonoBehaviour[] behaviours = root.GetComponentsInChildren<MonoBehaviour>(true);
        foreach (MonoBehaviour behaviour in behaviours)
        {
            if (behaviour == null)
            {
                continue;
            }

            if (behaviour.GetType().FullName == "SlimUI.ModernMenu.ThemedUIElement")
            {
                Object.DestroyImmediate(behaviour);
            }
        }
    }

    static void FixMainMenuScene()
    {
        if (!System.IO.File.Exists(MainMenuScenePath))
        {
            return;
        }

        SceneSetup[] setup = EditorSceneManager.GetSceneManagerSetup();
        Scene scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);

        foreach (TMP_Text text in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include))
        {
            FixTextComponent(text);
            EditorUtility.SetDirty(text);
        }

        EditorSceneManager.SaveScene(scene);

        if (setup != null && setup.Length > 0)
        {
            EditorSceneManager.RestoreSceneManagerSetup(setup);
        }
    }

    static void FixTextComponent(TMP_Text text)
    {
        GameObject go = text.gameObject;
        string content = text.text;
        float fontSize = text.fontSize;
        float fontSizeMin = text.fontSizeMin;
        float fontSizeMax = text.fontSizeMax;
        bool autoSize = text.enableAutoSizing;
        TextAlignmentOptions alignment = text.alignment;
        Color color = text.color;
        bool raycast = text.raycastTarget;

        if (text is not TextMeshProUGUI)
        {
            Object.DestroyImmediate(text);
            RemoveMeshComponents(go);

            if (go.GetComponent<CanvasRenderer>() == null)
            {
                go.AddComponent<CanvasRenderer>();
            }

            go.AddComponent<TextMeshProUGUI>();
        }

        TextMeshProUGUI ugui = go.GetComponent<TextMeshProUGUI>();
        ugui.text = content;
        ugui.fontSize = fontSize;
        ugui.fontSizeMin = fontSizeMin;
        ugui.fontSizeMax = fontSizeMax;
        ugui.enableAutoSizing = autoSize;
        ugui.alignment = alignment;
        ugui.color = color;
        ugui.raycastTarget = raycast;

        ApplyLiberationSans(ugui);
    }

    static void RemoveMeshComponents(GameObject go)
    {
        MeshRenderer meshRenderer = go.GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            Object.DestroyImmediate(meshRenderer);
        }

        MeshFilter meshFilter = go.GetComponent<MeshFilter>();
        if (meshFilter != null)
        {
            Object.DestroyImmediate(meshFilter);
        }
    }

    static void ApplyLiberationSans(TMP_Text text)
    {
        TMP_FontAsset font = Resources.Load<TMP_FontAsset>(LiberationSansResourcesPath);
        if (font == null)
        {
            Debug.LogError("MenuUiPrefabsFixer: LiberationSans SDF not found in Resources.");
            return;
        }

        text.font = font;
        if (font.material != null)
        {
            text.fontSharedMaterial = font.material;
        }
    }
}
