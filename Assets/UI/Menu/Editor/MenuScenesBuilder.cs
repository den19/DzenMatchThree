using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class MenuScenesBuilder
{
    const string ScenesFolder = "Assets/UI/Menu/Scenes";
    const string ShellPrefabPath = "Assets/UI/Menu/Prefabs/MenuSceneShell.prefab";
    const string InputActionsPath = "Assets/InputSystem_Actions.inputactions";

    [MenuItem("Tools/Menu/Build Menu Scenes")]
    public static void BuildAll()
    {
        Scene previousScene = EditorSceneManager.GetActiveScene();
        string previousPath = previousScene.path;

        try
        {
            BuildScene("SettingsMenu", "SETTINGS", BuildSettingsContent);
            BuildScene("AboutMenu", "ABOUT", BuildAboutContent);
            BuildScene("AchievementsMenu", "ACHIEVEMENTS", BuildAchievementsContent);
            BuildScene("StatisticsMenu", "STATISTICS", BuildStatisticsContent);
            AddScenesToBuildSettings();
            AssetDatabase.SaveAssets();
            Debug.Log("MenuScenesBuilder: menu sub-scenes created.");
        }
        finally
        {
            if (!string.IsNullOrEmpty(previousPath))
            {
                EditorSceneManager.OpenScene(previousPath);
            }
        }
    }

    static void BuildScene(string sceneName, string title, System.Action<Transform> buildContent)
    {
        Directory.CreateDirectory(ScenesFolder);
        string scenePath = $"{ScenesFolder}/{sceneName}.unity";

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateCamera();
        Canvas canvas = CreateCanvas(out EventSystem _);
        Transform shellRoot = InstantiateShell(canvas.transform);

        Transform contentPanel = shellRoot.Find("ContentPanel");
        if (contentPanel == null)
        {
            Debug.LogError("MenuScenesBuilder: ContentPanel not found in MenuSceneShell.");
            return;
        }

        Transform titleTransform = shellRoot.Find("Header/Title");
        if (titleTransform != null)
        {
            MenuSceneTitle titleComponent = titleTransform.gameObject.AddComponent<MenuSceneTitle>();
            SerializedObject so = new SerializedObject(titleComponent);
            so.FindProperty("title").stringValue = title;
            so.FindProperty("titleText").objectReferenceValue = titleTransform.GetComponent<TMP_Text>();
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        canvas.gameObject.AddComponent<MenuUiFontBootstrap>();
        buildContent(contentPanel);

        EditorSceneManager.SaveScene(scene, scenePath);
    }

    static void CreateCamera()
    {
        GameObject cameraGo = new GameObject("Main Camera");
        cameraGo.tag = "MainCamera";
        Camera camera = cameraGo.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.0627451f, 0.07450981f, 0.11764706f, 1f);
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        cameraGo.transform.position = new Vector3(0f, 0f, -10f);
        cameraGo.AddComponent<AudioListener>();
    }

    static Canvas CreateCanvas(out EventSystem eventSystem)
    {
        GameObject canvasGo = new GameObject("Canvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();
        MenuPolishInstaller.InstallOnCanvas(canvasGo);

        GameObject eventSystemGo = new GameObject("EventSystem");
        eventSystem = eventSystemGo.AddComponent<EventSystem>();

        InputSystemUIInputModule inputModule = eventSystemGo.AddComponent<InputSystemUIInputModule>();
        InputActionAsset actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
        if (actions != null)
        {
            inputModule.actionsAsset = actions;
        }

        return canvas;
    }

    static Transform InstantiateShell(Transform canvasTransform)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ShellPrefabPath);
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, canvasTransform);
        RectTransform rect = instance.GetComponent<RectTransform>();
        StretchFull(rect);
        return instance.transform;
    }

    static void BuildSettingsContent(Transform parent)
    {
        GameObject root = CreateVerticalGroup(parent, "SettingsContent", 24f);
        MenuSettingsController controller = root.AddComponent<MenuSettingsController>();

        var soundRow = CreateToggleRow(root.transform, "In-Game Sound", "On", "Off");
        var vibrationRow = CreateToggleRow(root.transform, "Vibration", "On", "Off");
        var difficultyRow = CreateChoiceRow(root.transform, "Difficulty", "Easy", "Medium", "Hard");

        SerializedObject so = new SerializedObject(controller);
        BindToggle(so, soundRow, "sound");
        BindToggle(so, vibrationRow, "vibration");
        BindChoice(so, difficultyRow, "easy", "medium", "hard");
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void BuildAboutContent(Transform parent)
    {
        CreateStub(parent, "About",
            "Dzen Match Three\n\nA calm, meditative match-3 experience.\nVersion: " + Application.version +
            "\n\nMore details coming soon.");
    }

    static void BuildAchievementsContent(Transform parent)
    {
        CreateStub(parent, "Achievements",
            "Your achievements will appear here soon.\n\n" +
            "• First match — coming soon\n" +
            "• Level 1 cleared — coming soon\n" +
            "• Level 3 cleared — coming soon");
    }

    static void BuildStatisticsContent(Transform parent)
    {
        CreateStub(parent, "Statistics",
            "Games played: —\n" +
            "Best score: —\n" +
            "Levels cleared: —\n\n" +
            "Stats tracking arrives in a future update.");
    }

    static void CreateStub(Transform parent, string title, string body)
    {
        GameObject panel = CreateTextBlock(parent, title, body, 34);
        MenuStubPageController stub = panel.AddComponent<MenuStubPageController>();
        SerializedObject so = new SerializedObject(stub);
        so.FindProperty("bodyText").stringValue = body;
        so.FindProperty("bodyLabel").objectReferenceValue = panel.GetComponent<TMP_Text>();
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static GameObject CreateVerticalGroup(Transform parent, string name, float spacing)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        StretchFull(go.GetComponent<RectTransform>());

        VerticalLayoutGroup layout = go.AddComponent<VerticalLayoutGroup>();
        layout.spacing = spacing;
        layout.padding = new RectOffset(32, 32, 32, 32);
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        return go;
    }

    struct ToggleRowRefs
    {
        public Button onButton;
        public Button offButton;
        public GameObject onLine;
        public GameObject offLine;
    }

    struct ChoiceRowRefs
    {
        public Button option1;
        public Button option2;
        public Button option3;
        public GameObject line1;
        public GameObject line2;
        public GameObject line3;
    }

    static ToggleRowRefs CreateToggleRow(Transform parent, string label, string onLabel, string offLabel)
    {
        GameObject row = CreateRow(parent, label, 120f);
        Transform options = row.transform.Find("Options");

        ToggleRowRefs refs = new ToggleRowRefs();
        refs.onButton = CreateOptionButton(options, onLabel, out refs.onLine);
        refs.offButton = CreateOptionButton(options, offLabel, out refs.offLine);
        return refs;
    }

    static ChoiceRowRefs CreateChoiceRow(Transform parent, string label, string o1, string o2, string o3)
    {
        GameObject row = CreateRow(parent, label, 150f);
        Transform options = row.transform.Find("Options");

        ChoiceRowRefs refs = new ChoiceRowRefs();
        refs.option1 = CreateOptionButton(options, o1, out refs.line1);
        refs.option2 = CreateOptionButton(options, o2, out refs.line2);
        refs.option3 = CreateOptionButton(options, o3, out refs.line3);
        return refs;
    }

    static GameObject CreateRow(Transform parent, string label, float height)
    {
        GameObject row = new GameObject("Row", typeof(RectTransform), typeof(LayoutElement));
        row.transform.SetParent(parent, false);
        LayoutElement le = row.GetComponent<LayoutElement>();
        le.minHeight = height;
        le.preferredHeight = height;

        HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 16f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;

        GameObject labelGo = CreateTextBlock(row.transform, label, label, 28);
        LayoutElement labelLayout = labelGo.AddComponent<LayoutElement>();
        labelLayout.flexibleWidth = 1.2f;

        GameObject options = new GameObject("Options", typeof(RectTransform));
        options.transform.SetParent(row.transform, false);
        HorizontalLayoutGroup optionsLayout = options.AddComponent<HorizontalLayoutGroup>();
        optionsLayout.spacing = 8f;
        optionsLayout.childAlignment = TextAnchor.MiddleCenter;
        optionsLayout.childControlWidth = true;
        optionsLayout.childControlHeight = true;
        optionsLayout.childForceExpandWidth = true;
        optionsLayout.childForceExpandHeight = true;
        LayoutElement optionsLe = options.AddComponent<LayoutElement>();
        optionsLe.flexibleWidth = 2f;

        return row;
    }

    static Button CreateOptionButton(Transform parent, string text, out GameObject underline)
    {
        GameObject buttonGo = new GameObject("Option_" + text, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonGo.transform.SetParent(parent, false);

        Image image = buttonGo.GetComponent<Image>();
        image.color = new Color(1f, 0.6862745f, 0f, 1f);
        image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        image.type = Image.Type.Sliced;

        Button button = buttonGo.GetComponent<Button>();
        buttonGo.AddComponent<MenuButtonSfx>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(1f, 0.8f, 0.4f, 1f);
        colors.pressedColor = new Color(0.85f, 0.55f, 0f, 1f);
        button.colors = colors;

        GameObject labelGo = CreateTextBlock(buttonGo.transform, "Label", text, 24);
        StretchFull(labelGo.GetComponent<RectTransform>());

        underline = new GameObject("Underline", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        underline.transform.SetParent(buttonGo.transform, false);
        Image underlineImage = underline.GetComponent<Image>();
        underlineImage.color = Color.white;
        RectTransform underlineRect = underline.GetComponent<RectTransform>();
        underlineRect.anchorMin = new Vector2(0.1f, 0f);
        underlineRect.anchorMax = new Vector2(0.9f, 0f);
        underlineRect.pivot = new Vector2(0.5f, 0f);
        underlineRect.sizeDelta = new Vector2(0f, 4f);
        underlineRect.anchoredPosition = new Vector2(0f, 6f);
        underline.SetActive(false);

        return button;
    }

    static GameObject CreateTextBlock(Transform parent, string name, string text, float fontSize)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if (font != null)
        {
            tmp.font = font;
            if (font.material != null)
            {
                tmp.fontSharedMaterial = font.material;
            }
        }
        return go;
    }

    static void BindToggle(SerializedObject controller, ToggleRowRefs row, string prefix)
    {
        controller.FindProperty(prefix + "OnButton").objectReferenceValue = row.onButton;
        controller.FindProperty(prefix + "OffButton").objectReferenceValue = row.offButton;
        controller.FindProperty(prefix + "OnLine").objectReferenceValue = row.onLine;
        controller.FindProperty(prefix + "OffLine").objectReferenceValue = row.offLine;
    }

    static void BindChoice(SerializedObject controller, ChoiceRowRefs row, string p1, string p2, string p3)
    {
        controller.FindProperty(p1 + "Button").objectReferenceValue = row.option1;
        controller.FindProperty(p2 + "Button").objectReferenceValue = row.option2;
        controller.FindProperty(p3 + "Button").objectReferenceValue = row.option3;
        controller.FindProperty(p1 + "Line").objectReferenceValue = row.line1;
        controller.FindProperty(p2 + "Line").objectReferenceValue = row.line2;
        controller.FindProperty(p3 + "Line").objectReferenceValue = row.line3;
    }

    static void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    static void AddScenesToBuildSettings()
    {
        string[] scenePaths =
        {
            "Assets/UI/Menu/Scenes/SettingsMenu.unity",
            "Assets/UI/Menu/Scenes/AboutMenu.unity",
            "Assets/UI/Menu/Scenes/AchievementsMenu.unity",
            "Assets/UI/Menu/Scenes/StatisticsMenu.unity"
        };

        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        foreach (string path in scenePaths)
        {
            if (!scenes.Exists(s => s.path == path))
            {
                scenes.Add(new EditorBuildSettingsScene(path, true));
            }
        }

        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
