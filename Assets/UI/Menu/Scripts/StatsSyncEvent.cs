using System;

[Serializable]
public class StatsSyncEvent
{
    public string gameId;
    public string eventId;
    public string playerId;
    public string displayName;
    public string type;
    public int levelIndex;
    public int score;
    public int gamesPlayed;
    public int bestScore;
    public int levelsClearedMask;
    public string completedAtUtc;
    public bool synced;
}

[Serializable]
public class StatsSyncQueueFile
{
    public StatsSyncEvent[] events = Array.Empty<StatsSyncEvent>();
}

/// <summary>
/// POST body for /api/events — gameId at batch level and on each event.
/// </summary>
[Serializable]
public class StatsSyncEventBatch
{
    public string gameId;
    public StatsSyncEvent[] events;
}
