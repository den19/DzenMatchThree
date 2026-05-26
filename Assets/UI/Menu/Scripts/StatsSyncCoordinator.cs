using System;
using UnityEngine;

public enum StatsSyncDisplayStatus
{
    Offline,
    Pending,
    Synced
}

/// <summary>
/// Offline-first stats sync orchestration (HTTP client; PostgreSQL backend deferred).
/// </summary>
public static class StatsSyncCoordinator
{
    public static event Action SyncStateChanged;

    static IGameStatsSyncService service;
    static bool lastSyncSucceeded;
    static bool syncInProgress;

    public static StatsSyncDisplayStatus DisplayStatus
    {
        get
        {
            if (!HasInternet())
            {
                return StatsSyncDisplayStatus.Offline;
            }

            if (StatsSyncQueue.HasPending)
            {
                return StatsSyncDisplayStatus.Pending;
            }

            return lastSyncSucceeded ? StatsSyncDisplayStatus.Synced : StatsSyncDisplayStatus.Pending;
        }
    }

    public static string StatusLabel
    {
        get
        {
            switch (DisplayStatus)
            {
                case StatsSyncDisplayStatus.Offline:
                    return "Offline";
                case StatsSyncDisplayStatus.Pending:
                    return "Pending";
                default:
                    return "Synced";
            }
        }
    }

    static IGameStatsSyncService Service
    {
        get
        {
            if (service == null)
            {
                service = CreateService(StatsSyncConfig.Load());
            }

            return service;
        }
    }

    static IGameStatsSyncService CreateService(StatsSyncConfig config)
    {
        if (config != null && config.useStubService)
        {
            return new GameStatsSyncServiceStub(config);
        }

        return new HttpStatsSyncService(config);
    }

    public static void TrySync()
    {
        if (syncInProgress)
        {
            return;
        }

        StatsSyncConfig config = StatsSyncConfig.Load();
        if (config != null && !config.syncEnabled)
        {
            NotifyChanged();
            return;
        }

        if (!HasInternet())
        {
            NotifyChanged();
            return;
        }

        if (!StatsSyncQueue.HasPending)
        {
            lastSyncSucceeded = Service.HealthCheck();
            NotifyChanged();
            return;
        }

        syncInProgress = true;
        try
        {
            if (!Service.HealthCheck())
            {
                lastSyncSucceeded = false;
                return;
            }

            StatsSyncEvent[] pending = StatsSyncQueue.GetPendingEvents();
            if (Service.UploadEvents(pending))
            {
                foreach (StatsSyncEvent item in pending)
                {
                    StatsSyncQueue.MarkSynced(item.eventId);
                }

                lastSyncSucceeded = true;
            }
            else
            {
                lastSyncSucceeded = false;
            }
        }
        finally
        {
            syncInProgress = false;
            NotifyChanged();
        }
    }

    public static void RecordLevelCompleted(int levelIndex, int score)
    {
        GameProgress.RecordLevelCompleted(levelIndex, score);
        StatsSyncQueue.EnqueueLevelCompleted(levelIndex, score);
        TrySync();
    }

    static bool HasInternet()
    {
        return Application.internetReachability != NetworkReachability.NotReachable;
    }

    static void NotifyChanged()
    {
        SyncStateChanged?.Invoke();
    }
}
