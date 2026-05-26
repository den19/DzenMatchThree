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
        bodyLabel.text =
            "Playing as: " + playerName + "\n\n" +
            "Games played: " + GameProgress.GamesPlayed + "\n" +
            "Best score: " + GameProgress.BestScore + "\n" +
            "Levels cleared: " + GameProgress.ClearedLevelCount + " / " + GameProgress.LevelCount + "\n\n" +
            "Level 1: " + FormatLevelStatus(0) + "\n" +
            "Level 2: " + FormatLevelStatus(1) + "\n" +
            "Level 3: " + FormatLevelStatus(2) + "\n\n" +
            "Sync: " + StatsSyncCoordinator.StatusLabel;

        MenuUiFonts.ApplyToText(bodyLabel);
    }

    static string FormatLevelStatus(int levelIndex)
    {
        return GameProgress.IsLevelCleared(levelIndex) ? "Cleared" : "Not cleared";
    }
}
