using System.Text;
using TMPro;
using UnityEngine;

public class MenuStatisticsController : MonoBehaviour
{
    [SerializeField] TMP_Text bodyLabel;

    void OnEnable()
    {
        Refresh();
    }

    void Awake()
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

        string playerName = GameProfile.HasDisplayName ? GameProfile.DisplayName : "—";
        var text = new StringBuilder();
        text.Append("Игрок: ").Append(playerName).Append("\n\n");
        text.Append("Партий сыграно: ").Append(GameProgress.GamesPlayed).Append("\n");
        text.Append("Лучший счёт: ").Append(GameProgress.BestScore).Append("\n");
        text.Append("Матчей: ").Append(GameProgress.TotalMatches).Append("\n");
        text.Append("Уровней пройдено: ").Append(GameProgress.ClearedLevelCount)
            .Append(" / ").Append(GameProgress.LevelCount).Append("\n\n");

        for (int i = 0; i < GameProgress.LevelCount; i++)
        {
            text.Append("Уровень ").Append(i + 1).Append(": ")
                .Append(FormatLevelStatus(i)).Append("\n");
        }

        bodyLabel.text = text.ToString();
        MenuUiFonts.ApplyToText(bodyLabel);
    }

    static string FormatLevelStatus(int levelIndex)
    {
        return GameProgress.IsLevelCleared(levelIndex) ? MenuRu.Cleared : MenuRu.NotCleared;
    }
}
