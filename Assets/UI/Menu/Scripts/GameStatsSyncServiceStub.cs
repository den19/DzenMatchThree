using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Dev-only stub when StatsSyncConfig.useStubService is enabled.
/// </summary>
public class GameStatsSyncServiceStub : IGameStatsSyncService
{
    readonly StatsSyncConfig config;

    public GameStatsSyncServiceStub(StatsSyncConfig config)
    {
        this.config = config;
    }

    public bool HealthCheck()
    {
        if (config != null && config.stubSimulateOnline)
        {
            return true;
        }

        return false;
    }

    public bool UploadEvents(IReadOnlyList<StatsSyncEvent> events)
    {
        if (events == null || events.Count == 0)
        {
            return true;
        }

        if (config != null && config.stubSimulateSuccessfulUpload)
        {
            Debug.Log($"StatsSync stub: uploaded {events.Count} event(s).");
            return true;
        }

        Debug.Log($"StatsSync stub: skipped upload for {events.Count} pending event(s).");
        return false;
    }
}
