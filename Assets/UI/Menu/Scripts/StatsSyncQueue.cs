using System;
using System.IO;
using UnityEngine;

/// <summary>
/// Local queue of stats events waiting for server upload.
/// </summary>
public static class StatsSyncQueue
{
    const string QueueFileName = "stats_sync_queue.json";

    static StatsSyncQueueFile cachedFile;

    public static bool HasPending
    {
        get
        {
            EnsureLoaded();
            foreach (StatsSyncEvent item in cachedFile.events)
            {
                if (item != null && !item.synced)
                {
                    return true;
                }
            }

            return false;
        }
    }

    public static int PendingCount
    {
        get
        {
            EnsureLoaded();
            int count = 0;
            foreach (StatsSyncEvent item in cachedFile.events)
            {
                if (item != null && !item.synced)
                {
                    count++;
                }
            }

            return count;
        }
    }

    public static void EnqueueLevelCompleted(int levelIndex, int score)
    {
        EnsureLoaded();
        StatsSyncConfig config = StatsSyncConfig.Load();
        var syncEvent = new StatsSyncEvent
        {
            gameId = config != null ? config.ResolveGameId() : StatsSyncConfig.DefaultGameId,
            eventId = Guid.NewGuid().ToString("N"),
            playerId = GameProfile.PlayerId,
            displayName = GameProfile.DisplayName,
            type = "level_completed",
            levelIndex = levelIndex,
            score = score,
            gamesPlayed = GameProgress.GamesPlayed,
            bestScore = GameProgress.BestScore,
            levelsClearedMask = PlayerPrefs.GetInt("StatsLevelsClearedMask", 0),
            completedAtUtc = DateTime.UtcNow.ToString("o"),
            synced = false
        };

        StatsSyncEvent[] events = cachedFile.events ?? Array.Empty<StatsSyncEvent>();
        var expanded = new StatsSyncEvent[events.Length + 1];
        Array.Copy(events, expanded, events.Length);
        expanded[events.Length] = syncEvent;
        cachedFile.events = expanded;
        Save();
    }

    public static StatsSyncEvent[] GetPendingEvents()
    {
        EnsureLoaded();
        int pending = PendingCount;
        if (pending == 0)
        {
            return Array.Empty<StatsSyncEvent>();
        }

        var result = new StatsSyncEvent[pending];
        int index = 0;
        foreach (StatsSyncEvent item in cachedFile.events)
        {
            if (item != null && !item.synced)
            {
                result[index++] = item;
            }
        }

        return result;
    }

    public static void MarkSynced(string eventId)
    {
        EnsureLoaded();
        foreach (StatsSyncEvent item in cachedFile.events)
        {
            if (item != null && item.eventId == eventId)
            {
                item.synced = true;
            }
        }

        Save();
    }

    public static void MarkAllPendingSynced()
    {
        EnsureLoaded();
        foreach (StatsSyncEvent item in cachedFile.events)
        {
            if (item != null && !item.synced)
            {
                item.synced = true;
            }
        }

        Save();
    }

    static void EnsureLoaded()
    {
        if (cachedFile != null)
        {
            return;
        }

        string path = GetQueuePath();
        if (!File.Exists(path))
        {
            cachedFile = new StatsSyncQueueFile();
            return;
        }

        try
        {
            string json = File.ReadAllText(path);
            cachedFile = JsonUtility.FromJson<StatsSyncQueueFile>(json) ?? new StatsSyncQueueFile();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("StatsSyncQueue: failed to read queue, resetting. " + ex.Message);
            cachedFile = new StatsSyncQueueFile();
        }
    }

    static void Save()
    {
        string path = GetQueuePath();
        string directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonUtility.ToJson(cachedFile, true);
        File.WriteAllText(path, json);
    }

    static string GetQueuePath()
    {
        return Path.Combine(Application.persistentDataPath, QueueFileName);
    }
}
