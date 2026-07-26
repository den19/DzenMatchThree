using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// About / Achievements body pages (replaces EN stub copy at runtime).
/// </summary>
public class MenuStubPageController : MonoBehaviour
{
    [TextArea(2, 6)]
    [SerializeField] string bodyText;
    [SerializeField] TMP_Text bodyLabel;

    void Awake()
    {
        EnsureLabel();
        Refresh();
    }

    void OnEnable()
    {
        EnsureLabel();
        Refresh();
    }

    void EnsureLabel()
    {
        if (bodyLabel == null)
        {
            bodyLabel = GetComponentInChildren<TMP_Text>();
        }
    }

    void Refresh()
    {
        if (bodyLabel == null)
        {
            return;
        }

        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == MenuNavigation.About || gameObject.name == "About")
        {
            bodyLabel.text = MenuRu.BuildAboutText(Application.version);
        }
        else if (sceneName == MenuNavigation.Achievements || gameObject.name == "Achievements")
        {
            bodyLabel.text = BuildAchievementsText();
        }
        else if (!string.IsNullOrEmpty(bodyText))
        {
            bodyLabel.text = bodyText;
        }

        MenuUiFonts.ApplyToText(bodyLabel);
    }

    static string BuildAchievementsText()
    {
        var text = new StringBuilder();
        text.AppendLine("Ваши достижения:");
        text.AppendLine();
        AppendAchievement(text, "Первый матч", GameProgress.TotalMatches >= 1);
        AppendAchievement(text, "Пройден уровень 1", GameProgress.IsLevelCleared(0));
        AppendAchievement(text, "Пройден уровень 5", GameProgress.IsLevelCleared(4));
        AppendAchievement(text, "Пройден уровень 10", GameProgress.IsLevelCleared(9));
        AppendAchievement(text, "Лучший счёт 5000+", GameProgress.BestScore >= 5000);
        return text.ToString().TrimEnd();
    }

    static void AppendAchievement(StringBuilder text, string title, bool unlocked)
    {
        text.Append(unlocked ? "✓  " : "○  ");
        text.Append(title);
        text.Append(unlocked ? "  — получено" : "  — ещё нет");
        text.Append('\n');
    }
}
