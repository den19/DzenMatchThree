using UnityEngine;

[CreateAssetMenu(fileName = "StatsSyncConfig", menuName = "Dzen/Stats Sync Config")]
public class StatsSyncConfig : ScriptableObject
{
    public const string DefaultGameId = "dzen-match-three";

    [Header("Game")]
    [Tooltip("Unique id for this game across the stats platform (multi-game PostgreSQL backend).")]
    public string gameId = DefaultGameId;

    [Header("Server")]
    public bool syncEnabled = true;
    public string baseUrl = "https://stats.example.local";
    public string healthPath = "/health";
    public string eventsPath = "/api/events";
    public float requestTimeoutSeconds = 3f;

    [Header("Dev")]
    [Tooltip("Use offline stub instead of HTTP (Play Mode without backend).")]
    public bool useStubService;

    [Tooltip("Stub only: pretend server is online.")]
    public bool stubSimulateOnline;

    [Tooltip("Stub only: pretend upload succeeded.")]
    public bool stubSimulateSuccessfulUpload;

    static StatsSyncConfig cached;

    public static StatsSyncConfig Load()
    {
        if (cached != null)
        {
            return cached;
        }

        cached = Resources.Load<StatsSyncConfig>("StatsSyncConfig");
        if (cached == null)
        {
            cached = CreateInstance<StatsSyncConfig>();
        }

        return cached;
    }

    public string ResolveGameId()
    {
        return string.IsNullOrWhiteSpace(gameId) ? DefaultGameId : gameId.Trim();
    }

    public string BuildUrl(string path)
    {
        string root = (baseUrl ?? string.Empty).TrimEnd('/');
        string suffix = string.IsNullOrEmpty(path) ? string.Empty : path.TrimStart('/');
        return string.IsNullOrEmpty(suffix) ? root : root + "/" + suffix;
    }
}
