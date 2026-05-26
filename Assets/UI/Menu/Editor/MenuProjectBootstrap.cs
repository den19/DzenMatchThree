using System.IO;
using UnityEditor;

[InitializeOnLoad]
public static class MenuProjectBootstrap
{
    static readonly string[] RequiredScenes =
    {
        "Assets/UI/Menu/Scenes/LevelSelectMenu.unity",
        "Assets/UI/Menu/Scenes/SettingsMenu.unity",
        "Assets/UI/Menu/Scenes/AboutMenu.unity",
        "Assets/UI/Menu/Scenes/AchievementsMenu.unity",
        "Assets/UI/Menu/Scenes/StatisticsMenu.unity"
    };

    static MenuProjectBootstrap()
    {
        EditorApplication.delayCall += Bootstrap;
    }

    [MenuItem("Tools/Menu/Rebuild Menu Scenes")]
    public static void RebuildMenuScenes()
    {
        MenuScenesBuilder.BuildAll();
    }

    static void Bootstrap()
    {
        if (MenuUiPrefabsFixer.MenuTextNeedsFix())
        {
            MenuUiPrefabsFixer.FixAll();
        }

        foreach (string scenePath in RequiredScenes)
        {
            if (!File.Exists(scenePath))
            {
                MenuScenesBuilder.BuildAll();
                return;
            }
        }
    }
}
