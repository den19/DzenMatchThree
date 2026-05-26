using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MenuPolishInstaller
{
    const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
    const string MenuButtonPrefabPath = "Assets/UI/Menu/Prefabs/MenuButton.prefab";
    const string MenuSceneShellPrefabPath = "Assets/UI/Menu/Prefabs/MenuSceneShell.prefab";
    const string ClickClipPath = "Assets/SlimUI/Modern Menu 1/Audio/Clicks/SFX_Click_Mechanical.mp3";
    const string NavigateClipPath = "Assets/SlimUI/Modern Menu 1/Audio/Clicks/SFX_Click_Whoosh.mp3";

    [MenuItem("Tools/Menu/Install Menu Polish")]
    public static void InstallAll()
    {
        InstallMenuButtonPrefab();
        InstallMenuSceneShellPrefab();
        InstallMainMenuScene();
        MenuScenesBuilder.BuildAll();
        AssetDatabase.SaveAssets();
        Debug.Log("MenuPolishInstaller: fade, SFX, and back-button polish installed.");
    }

    public static void InstallOnCanvas(GameObject canvasGo)
    {
        if (canvasGo.GetComponent<CanvasGroup>() == null)
        {
            canvasGo.AddComponent<CanvasGroup>();
        }

        if (canvasGo.GetComponent<MenuTransition>() == null)
        {
            canvasGo.AddComponent<MenuTransition>();
        }

        if (canvasGo.GetComponent<MenuBackInput>() == null)
        {
            canvasGo.AddComponent<MenuBackInput>();
        }

        MenuAudio audio = canvasGo.GetComponent<MenuAudio>();
        if (audio == null)
        {
            audio = canvasGo.AddComponent<MenuAudio>();
        }

        SerializedObject audioData = new SerializedObject(audio);
        audioData.FindProperty("clickClip").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<AudioClip>(ClickClipPath);
        audioData.FindProperty("navigateClip").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<AudioClip>(NavigateClipPath);
        audioData.ApplyModifiedPropertiesWithoutUndo();
    }

    static void InstallMenuButtonPrefab()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(MenuButtonPrefabPath);
        if (root.GetComponent<MenuButtonSfx>() == null)
        {
            root.AddComponent<MenuButtonSfx>();
        }

        PrefabUtility.SaveAsPrefabAsset(root, MenuButtonPrefabPath);
        PrefabUtility.UnloadPrefabContents(root);
    }

    static void InstallMenuSceneShellPrefab()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(MenuSceneShellPrefabPath);
        Transform backButton = root.transform.Find("Header/BtnBack");
        if (backButton != null && backButton.GetComponent<MenuButtonSfx>() == null)
        {
            backButton.gameObject.AddComponent<MenuButtonSfx>();
        }

        PrefabUtility.SaveAsPrefabAsset(root, MenuSceneShellPrefabPath);
        PrefabUtility.UnloadPrefabContents(root);
    }

    static void InstallMainMenuScene()
    {
        if (!System.IO.File.Exists(MainMenuScenePath))
        {
            return;
        }

        SceneSetup[] setup = EditorSceneManager.GetSceneManagerSetup();
        Scene scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas != null)
        {
            InstallOnCanvas(canvas.gameObject);
            if (canvas.GetComponent<MenuPlayerNamePrompt>() == null)
            {
                canvas.gameObject.AddComponent<MenuPlayerNamePrompt>();
            }
        }

        EditorSceneManager.SaveScene(scene);

        if (setup != null && setup.Length > 0)
        {
            EditorSceneManager.RestoreSceneManagerSetup(setup);
        }
    }
}
