using System.Collections.Generic;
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

    const float SettingsLabelFontSize = 34f;
    const float SettingsControlFontSize = 29f;
    const float SettingsRowHeightToggle = 144f;
    const float SettingsRowHeightChoice = 180f;
    const float SettingsRowHeightSlider = 86f;
    const float SettingsVolumeValueWidth = 72f;
    const float VibrationDropdownItemHeight = 86f;
    const float VibrationDropdownListHeight = 624f;
    const float VibrationDropdownItemFontSize = 31f;

    [MenuItem("Tools/Menu/Build Menu Scenes")]
    public static void BuildAll()
    {
        Scene previousScene = EditorSceneManager.GetActiveScene();
        string previousPath = previousScene.path;

        try
        {
            BuildScene("LevelSelectMenu", "SELECT LEVEL", BuildLevelSelectContent);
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

    [MenuItem("Tools/Menu/Rebuild Settings Menu")]
    public static void BuildSettingsMenuOnly()
    {
        Scene previousScene = EditorSceneManager.GetActiveScene();
        string previousPath = previousScene.path;

        try
        {
            BuildScene("SettingsMenu", "SETTINGS", BuildSettingsContent);
            AddScenesToBuildSettings();
            AssetDatabase.SaveAssets();
            Debug.Log("MenuScenesBuilder: SettingsMenu rebuilt.");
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
        SliderRowRefs volumeRow = CreateSliderRow(root.transform, "Volume");
        TMP_Dropdown vibrationDropdown = CreateDropdownRow(root.transform, "Vibration");
        var difficultyRow = CreateChoiceRow(root.transform, "Difficulty", "Easy", "Medium", "Hard");

        SerializedObject so = new SerializedObject(controller);
        BindToggle(so, soundRow, "sound");
        so.FindProperty("volumeSlider").objectReferenceValue = volumeRow.slider;
        so.FindProperty("volumeValueLabel").objectReferenceValue = volumeRow.valueLabel;
        so.FindProperty("volumeSliderGroup").objectReferenceValue = volumeRow.sliderGroup;
        so.FindProperty("vibrationDropdown").objectReferenceValue = vibrationDropdown;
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
        GameObject panel = CreateTextBlock(parent, "StatisticsBody", "Loading statistics...", 30);
        TextMeshProUGUI bodyText = panel.GetComponent<TextMeshProUGUI>();
        bodyText.alignment = TextAlignmentOptions.TopLeft;
        LayoutElement layout = panel.AddComponent<LayoutElement>();

        layout.flexibleWidth = 1f;
        layout.flexibleHeight = 1f;

        MenuStatisticsController controller = panel.AddComponent<MenuStatisticsController>();
        SerializedObject so = new SerializedObject(controller);
        so.FindProperty("bodyLabel").objectReferenceValue = bodyText;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void BuildLevelSelectContent(Transform parent)
    {
        GameObject root = CreateVerticalGroup(parent, "LevelSelectContent", 20f);
        MenuLevelSelectController controller = root.AddComponent<MenuLevelSelectController>();

        Button[] buttons = new Button[GameProgress.LevelCount];
        CanvasGroup[] groups = new CanvasGroup[GameProgress.LevelCount];
        for (int i = 0; i < GameProgress.LevelCount; i++)
        {
            buttons[i] = CreateFullWidthLevelButton(root.transform, "Level " + (i + 1), out groups[i]);
        }

        SerializedObject so = new SerializedObject(controller);
        SerializedProperty buttonProperty = so.FindProperty("levelButtons");
        SerializedProperty groupProperty = so.FindProperty("levelButtonGroups");
        buttonProperty.arraySize = GameProgress.LevelCount;
        groupProperty.arraySize = GameProgress.LevelCount;
        for (int i = 0; i < GameProgress.LevelCount; i++)
        {
            buttonProperty.GetArrayElementAtIndex(i).objectReferenceValue = buttons[i];
            groupProperty.GetArrayElementAtIndex(i).objectReferenceValue = groups[i];
        }

        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static Button CreateFullWidthLevelButton(Transform parent, string label, out CanvasGroup buttonGroup)
    {
        GameObject row = new GameObject("Row_" + label, typeof(RectTransform), typeof(LayoutElement));
        row.transform.SetParent(parent, false);
        LayoutElement rowLayout = row.GetComponent<LayoutElement>();
        rowLayout.minHeight = SettingsRowHeightToggle;
        rowLayout.preferredHeight = SettingsRowHeightToggle;
        rowLayout.flexibleWidth = 1f;

        GameObject buttonRoot = new GameObject("ButtonRoot", typeof(RectTransform), typeof(CanvasGroup));
        buttonRoot.transform.SetParent(row.transform, false);
        StretchFull(buttonRoot.GetComponent<RectTransform>());
        buttonGroup = buttonRoot.GetComponent<CanvasGroup>();

        LayoutElement buttonLayout = buttonRoot.AddComponent<LayoutElement>();
        buttonLayout.flexibleWidth = 1f;
        buttonLayout.minHeight = SettingsRowHeightToggle - 16f;
        buttonLayout.preferredHeight = SettingsRowHeightToggle - 16f;

        GameObject buttonGo = new GameObject("LevelButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonGo.transform.SetParent(buttonRoot.transform, false);
        StretchFull(buttonGo.GetComponent<RectTransform>());

        Image image = buttonGo.GetComponent<Image>();
        image.color = MenuUiColors.GoldPrimary;
        image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        image.type = Image.Type.Sliced;

        Button button = buttonGo.GetComponent<Button>();
        buttonGo.AddComponent<MenuButtonSfx>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = MenuUiColors.GoldHighlight;
        colors.pressedColor = MenuUiColors.GoldPressed;
        button.colors = colors;

        GameObject labelGo = CreateTextBlock(buttonGo.transform, "Label", label, SettingsControlFontSize);
        StretchFull(labelGo.GetComponent<RectTransform>());
        return button;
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

    struct SliderRowRefs
    {
        public Slider slider;
        public TMP_Text valueLabel;
        public CanvasGroup sliderGroup;
    }

    static ToggleRowRefs CreateToggleRow(Transform parent, string label, string onLabel, string offLabel)
    {
        GameObject row = CreateRow(parent, label, SettingsRowHeightToggle);
        Transform options = row.transform.Find("Options");

        ToggleRowRefs refs = new ToggleRowRefs();
        refs.onButton = CreateOptionButton(options, onLabel, out refs.onLine);
        refs.offButton = CreateOptionButton(options, offLabel, out refs.offLine);
        return refs;
    }

    static ChoiceRowRefs CreateChoiceRow(Transform parent, string label, string o1, string o2, string o3)
    {
        GameObject row = CreateRow(parent, label, SettingsRowHeightChoice);
        Transform options = row.transform.Find("Options");

        ChoiceRowRefs refs = new ChoiceRowRefs();
        refs.option1 = CreateOptionButton(options, o1, out refs.line1);
        refs.option2 = CreateOptionButton(options, o2, out refs.line2);
        refs.option3 = CreateOptionButton(options, o3, out refs.line3);
        return refs;
    }

    static TMP_Dropdown CreateDropdownRow(Transform parent, string label)
    {
        GameObject row = CreateRow(parent, label, SettingsRowHeightToggle);
        Transform options = row.transform.Find("Options");
        return CreateStyledVibrationDropdown(options);
    }

    static SliderRowRefs CreateSliderRow(Transform parent, string label)
    {
        GameObject row = CreateRow(parent, label, SettingsRowHeightSlider);
        ApplySliderRowLayout(row);

        Transform options = row.transform.Find("Options");
        options.name = "VolumeOptions";
        ConfigureVolumeOptionsLayout(options);

        SliderRowRefs refs = new SliderRowRefs();
        refs.slider = CreateStyledVolumeSlider(options, out refs.valueLabel, out refs.sliderGroup);
        return refs;
    }

    static void ConfigureVolumeOptionsLayout(Transform options)
    {
        HorizontalLayoutGroup layout = options.GetComponent<HorizontalLayoutGroup>();
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = true;
        layout.childAlignment = TextAnchor.MiddleRight;
        layout.spacing = 8f;
    }

    static void ApplySliderRowLayout(GameObject row)
    {
        foreach (Transform child in row.transform)
        {
            LayoutElement layout = child.GetComponent<LayoutElement>();
            if (layout == null)
            {
                continue;
            }

            if (child.name == "Options")
            {
                layout.flexibleWidth = 4f;
            }
            else
            {
                layout.flexibleWidth = 0.5f;
            }
        }
    }

    static Slider CreateStyledVolumeSlider(Transform parent, out TMP_Text valueLabel, out CanvasGroup sliderGroup)
    {
        Sprite uiSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        Sprite knobSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        GameObject sliderRoot = new GameObject("VolumeSlider", typeof(RectTransform), typeof(CanvasGroup));
        sliderRoot.transform.SetParent(parent, false);
        sliderGroup = sliderRoot.GetComponent<CanvasGroup>();

        LayoutElement sliderLayout = sliderRoot.AddComponent<LayoutElement>();
        sliderLayout.minHeight = SettingsRowHeightSlider;
        sliderLayout.preferredHeight = SettingsRowHeightSlider;
        sliderLayout.flexibleWidth = 1f;
        sliderLayout.minWidth = 0f;

        GameObject valueLabelGo = CreateTextBlock(parent, "VolumeValue", "100%", SettingsControlFontSize);
        LayoutElement valueLayout = valueLabelGo.AddComponent<LayoutElement>();
        valueLayout.minWidth = SettingsVolumeValueWidth;
        valueLayout.preferredWidth = SettingsVolumeValueWidth;
        valueLayout.flexibleWidth = 0f;
        valueLabel = valueLabelGo.GetComponent<TextMeshProUGUI>();
        valueLabel.alignment = TextAlignmentOptions.MidlineRight;

        GameObject sliderGo = new GameObject("Slider", typeof(RectTransform), typeof(Slider));
        sliderGo.transform.SetParent(sliderRoot.transform, false);
        RectTransform sliderRect = sliderGo.GetComponent<RectTransform>();
        StretchFull(sliderRect);
        sliderRect.offsetMin = new Vector2(0f, 16f);
        sliderRect.offsetMax = new Vector2(0f, -16f);

        GameObject background = new GameObject("Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        background.transform.SetParent(sliderGo.transform, false);
        StretchFull(background.GetComponent<RectTransform>());
        Image backgroundImage = background.GetComponent<Image>();
        backgroundImage.sprite = uiSprite;
        backgroundImage.type = Image.Type.Sliced;
        backgroundImage.color = MenuUiColors.SliderTrack;

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(sliderGo.transform, false);
        RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
        fillAreaRect.anchorMin = new Vector2(0f, 0.25f);
        fillAreaRect.anchorMax = new Vector2(1f, 0.75f);
        fillAreaRect.offsetMin = new Vector2(8f, 0f);
        fillAreaRect.offsetMax = new Vector2(-8f, 0f);

        GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        fill.transform.SetParent(fillArea.transform, false);
        StretchFull(fill.GetComponent<RectTransform>());
        Image fillImage = fill.GetComponent<Image>();
        fillImage.sprite = uiSprite;
        fillImage.type = Image.Type.Sliced;
        fillImage.color = MenuUiColors.GoldPrimary;

        GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleArea.transform.SetParent(sliderGo.transform, false);
        RectTransform handleAreaRect = handleArea.GetComponent<RectTransform>();
        StretchFull(handleAreaRect);
        handleAreaRect.offsetMin = new Vector2(8f, 0f);
        handleAreaRect.offsetMax = new Vector2(-8f, 0f);

        GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        handle.transform.SetParent(handleArea.transform, false);
        RectTransform handleRect = handle.GetComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(32f, 32f);
        Image handleImage = handle.GetComponent<Image>();
        handleImage.sprite = knobSprite;
        handleImage.color = MenuUiColors.SliderHandle;

        Slider slider = sliderGo.GetComponent<Slider>();
        slider.fillRect = fill.GetComponent<RectTransform>();
        slider.handleRect = handleRect;
        slider.targetGraphic = handleImage;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.value = GameSettings.MasterVolume;

        ColorBlock colors = slider.colors;
        colors.normalColor = MenuUiColors.SliderHandle;
        colors.highlightedColor = MenuUiColors.SliderHandleHighlight;
        colors.pressedColor = MenuUiColors.GoldPressed;
        colors.selectedColor = MenuUiColors.SliderHandle;
        colors.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.5f);
        slider.colors = colors;

        return slider;
    }

    static TMP_Dropdown CreateStyledVibrationDropdown(Transform parent)
    {
        Sprite uiSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        Sprite dropdownArrow = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/DropdownArrow.psd");
        Color darkBg = new Color(0.0627451f, 0.07450981f, 0.11764706f, 0.95f);

        GameObject root = new GameObject("VibrationDropdown", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(TMP_Dropdown));
        root.transform.SetParent(parent, false);

        LayoutElement layoutElement = root.AddComponent<LayoutElement>();
        layoutElement.minHeight = VibrationDropdownItemHeight;
        layoutElement.preferredHeight = VibrationDropdownItemHeight;
        layoutElement.flexibleWidth = 1f;

        Image rootImage = root.GetComponent<Image>();
        rootImage.sprite = uiSprite;
        rootImage.type = Image.Type.Sliced;
        rootImage.color = MenuUiColors.GoldPrimary;

        GameObject labelGo = CreateTextBlock(root.transform, "Label", GameSettings.VibrationModeLabels[GameSettings.VibrationModeOn], SettingsControlFontSize);
        RectTransform labelRect = labelGo.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(16f, 8f);
        labelRect.offsetMax = new Vector2(-36f, -8f);
        TextMeshProUGUI captionText = labelGo.GetComponent<TextMeshProUGUI>();
        captionText.alignment = TextAlignmentOptions.MidlineLeft;
        captionText.color = new Color(0.08f, 0.1f, 0.16f, 1f);
        captionText.raycastTarget = false;

        GameObject arrowGo = new GameObject("Arrow", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        arrowGo.transform.SetParent(root.transform, false);
        Image arrowImage = arrowGo.GetComponent<Image>();
        arrowImage.sprite = dropdownArrow;
        arrowImage.color = Color.white;
        RectTransform arrowRect = arrowGo.GetComponent<RectTransform>();
        arrowRect.anchorMin = new Vector2(1f, 0.5f);
        arrowRect.anchorMax = new Vector2(1f, 0.5f);
        arrowRect.pivot = new Vector2(1f, 0.5f);
        arrowRect.sizeDelta = new Vector2(20f, 20f);
        arrowRect.anchoredPosition = new Vector2(-16f, 0f);

        GameObject template = new GameObject("Template", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(ScrollRect));
        template.transform.SetParent(root.transform, false);
        template.SetActive(false);

        Image templateImage = template.GetComponent<Image>();
        templateImage.sprite = uiSprite;
        templateImage.type = Image.Type.Sliced;
        templateImage.color = darkBg;

        RectTransform templateRect = template.GetComponent<RectTransform>();
        templateRect.anchorMin = new Vector2(0f, 0f);
        templateRect.anchorMax = new Vector2(1f, 0f);
        templateRect.pivot = new Vector2(0.5f, 1f);
        templateRect.anchoredPosition = Vector2.zero;
        templateRect.sizeDelta = new Vector2(0f, VibrationDropdownListHeight);

        ScrollRect scrollRect = template.GetComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;

        GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(CanvasRenderer), typeof(RectMask2D));
        viewport.transform.SetParent(template.transform, false);
        StretchFull(viewport.GetComponent<RectTransform>());

        GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        content.transform.SetParent(viewport.transform, false);
        RectTransform contentRect = content.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.anchoredPosition = Vector2.zero;
        contentRect.sizeDelta = new Vector2(0f, 0f);

        VerticalLayoutGroup contentLayout = content.GetComponent<VerticalLayoutGroup>();
        contentLayout.spacing = 4f;
        contentLayout.childControlWidth = true;
        contentLayout.childControlHeight = true;
        contentLayout.childForceExpandWidth = true;
        contentLayout.childForceExpandHeight = false;

        ContentSizeFitter contentFitter = content.GetComponent<ContentSizeFitter>();
        contentFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        contentFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scrollRect.viewport = viewport.GetComponent<RectTransform>();
        scrollRect.content = contentRect;

        GameObject item = new GameObject("Item", typeof(RectTransform), typeof(Toggle));
        item.transform.SetParent(content.transform, false);
        RectTransform itemRect = item.GetComponent<RectTransform>();
        itemRect.anchorMin = new Vector2(0f, 0.5f);
        itemRect.anchorMax = new Vector2(1f, 0.5f);
        itemRect.pivot = new Vector2(0.5f, 0.5f);
        itemRect.sizeDelta = new Vector2(0f, VibrationDropdownItemHeight);

        LayoutElement itemLayout = item.AddComponent<LayoutElement>();
        itemLayout.minHeight = VibrationDropdownItemHeight;
        itemLayout.preferredHeight = VibrationDropdownItemHeight;

        Toggle itemToggle = item.GetComponent<Toggle>();
        itemToggle.transition = Selectable.Transition.ColorTint;

        GameObject itemBackground = new GameObject("Item Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        itemBackground.transform.SetParent(item.transform, false);
        StretchFull(itemBackground.GetComponent<RectTransform>());
        Image itemBackgroundImage = itemBackground.GetComponent<Image>();
        itemBackgroundImage.sprite = uiSprite;
        itemBackgroundImage.type = Image.Type.Sliced;
        itemBackgroundImage.color = new Color(0.15f, 0.17f, 0.25f, 1f);
        itemToggle.targetGraphic = itemBackgroundImage;

        ColorBlock toggleColors = itemToggle.colors;
        toggleColors.normalColor = itemBackgroundImage.color;
        toggleColors.highlightedColor = MenuUiColors.GoldHighlight;
        toggleColors.pressedColor = MenuUiColors.GoldPressed;
        toggleColors.selectedColor = MenuUiColors.GoldPrimary;
        itemToggle.colors = toggleColors;

        GameObject itemLabelGo = CreateTextBlock(item.transform, "Item Label", "Option", VibrationDropdownItemFontSize);
        RectTransform itemLabelRect = itemLabelGo.GetComponent<RectTransform>();
        StretchFull(itemLabelRect);
        itemLabelRect.offsetMin = new Vector2(12f, 2f);
        itemLabelRect.offsetMax = new Vector2(-12f, -2f);
        TextMeshProUGUI itemText = itemLabelGo.GetComponent<TextMeshProUGUI>();
        itemText.alignment = TextAlignmentOptions.MidlineLeft;
        itemText.color = Color.white;
        itemText.raycastTarget = false;

        TMP_Dropdown dropdown = root.GetComponent<TMP_Dropdown>();
        dropdown.targetGraphic = rootImage;
        dropdown.captionText = captionText;
        dropdown.itemText = itemText;
        dropdown.template = templateRect;

        ColorBlock dropdownColors = dropdown.colors;
        dropdownColors.highlightedColor = MenuUiColors.GoldHighlight;
        dropdownColors.pressedColor = MenuUiColors.GoldPressed;
        dropdown.colors = dropdownColors;

        dropdown.options = new List<TMP_Dropdown.OptionData>();
        foreach (string optionLabel in GameSettings.VibrationModeLabels)
        {
            dropdown.options.Add(new TMP_Dropdown.OptionData(optionLabel));
        }

        dropdown.value = GameSettings.VibrationModeOn;
        dropdown.RefreshShownValue();
        return dropdown;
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

        GameObject labelGo = CreateTextBlock(row.transform, label, label, SettingsLabelFontSize);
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
        image.color = MenuUiColors.GoldPrimary;
        image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        image.type = Image.Type.Sliced;

        Button button = buttonGo.GetComponent<Button>();
        buttonGo.AddComponent<MenuButtonSfx>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = MenuUiColors.GoldHighlight;
        colors.pressedColor = MenuUiColors.GoldPressed;
        button.colors = colors;

        GameObject labelGo = CreateTextBlock(buttonGo.transform, "Label", text, SettingsControlFontSize);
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
            "Assets/UI/Menu/Scenes/LevelSelectMenu.unity",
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
