using System.Text;
using TMPro;
using UnityEngine;

public class MenuStatisticsController : MonoBehaviour
{
    [SerializeField] TMP_Text bodyLabel;

    void OnEnable()
    {
        StatsSyncCoordinator.SyncStateChanged += Refresh;
        StatsSyncCoordinator.TrySync();
        Refresh();
    }

    void OnDisable()
    {
        StatsSyncCoordinator.SyncStateChanged -= Refresh;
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
        text.Append("Playing as: ").Append(playerName).Append("\n\n");
        text.Append("Games played: ").Append(GameProgress.GamesPlayed).Append("\n");
        text.Append("Best score: ").Append(GameProgress.BestScore).Append("\n");
        text.Append("Levels cleared: ").Append(GameProgress.ClearedLevelCount)
            .Append(" / ").Append(GameProgress.LevelCount).Append("\n\n");

        for (int i = 0; i < GameProgress.LevelCount; i++)
        {
            text.Append("Level ").Append(i + 1).Append(": ")
                .Append(FormatLevelStatus(i)).Append("\n");
        }

        text.Append("\nSync: ").Append(StatsSyncCoordinator.StatusLabel);
        bodyLabel.text = text.ToString();

        MenuUiFonts.ApplyToText(bodyLabel);
    }

    static string FormatLevelStatus(int levelIndex)
    {
        return GameProgress.IsLevelCleared(levelIndex) ? "Cleared" : "Not cleared";
    }
}
