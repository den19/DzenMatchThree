using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Stats sync over HTTP (GET health, POST events JSON batch).
/// Backend (PostgreSQL API) is not deployed yet — requests fail gracefully until baseUrl is configured.
/// </summary>
public class HttpStatsSyncService : IGameStatsSyncService
{
    readonly StatsSyncConfig config;

    public HttpStatsSyncService(StatsSyncConfig config)
    {
        this.config = config;
    }

    public bool HealthCheck()
    {
        if (config == null || string.IsNullOrWhiteSpace(config.baseUrl))
        {
            return false;
        }

        string url = config.BuildUrl(config.healthPath);
        using UnityWebRequest request = UnityWebRequest.Get(url);
        ApplyTimeout(request);
        return SendBlocking(request);
    }

    public bool UploadEvents(IReadOnlyList<StatsSyncEvent> events)
    {
        if (events == null || events.Count == 0)
        {
            return true;
        }

        if (config == null || string.IsNullOrWhiteSpace(config.baseUrl))
        {
            Debug.LogWarning("HttpStatsSyncService: baseUrl is not configured.");
            return false;
        }

        string gameId = config.ResolveGameId();
        var payloadEvents = new StatsSyncEvent[events.Count];
        for (int i = 0; i < events.Count; i++)
        {
            payloadEvents[i] = PrepareEventForUpload(events[i], gameId);
        }

        var batch = new StatsSyncEventBatch
        {
            gameId = gameId,
            events = payloadEvents
        };

        string json = JsonUtility.ToJson(batch);
        string url = config.BuildUrl(config.eventsPath);

        using UnityWebRequest request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST);
        byte[] body = Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(body);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json; charset=utf-8");
        ApplyTimeout(request);

        if (!SendBlocking(request))
        {
            Debug.LogWarning($"HttpStatsSyncService: upload failed ({request.responseCode}): {request.error}");
            return false;
        }

        Debug.Log($"HttpStatsSyncService: uploaded {events.Count} event(s) to {url}.");
        return true;
    }

    static StatsSyncEvent PrepareEventForUpload(StatsSyncEvent source, string gameId)
    {
        var copy = new StatsSyncEvent
        {
            gameId = string.IsNullOrWhiteSpace(source.gameId) ? gameId : source.gameId,
            eventId = source.eventId,
            playerId = source.playerId,
            displayName = source.displayName,
            type = source.type,
            levelIndex = source.levelIndex,
            score = source.score,
            gamesPlayed = source.gamesPlayed,
            bestScore = source.bestScore,
            levelsClearedMask = source.levelsClearedMask,
            completedAtUtc = source.completedAtUtc,
            synced = false
        };

        return copy;
    }

    void ApplyTimeout(UnityWebRequest request)
    {
        float timeout = config != null ? config.requestTimeoutSeconds : 3f;
        request.timeout = Mathf.Max(1, Mathf.CeilToInt(timeout));
    }

    static bool SendBlocking(UnityWebRequest request)
    {
        UnityWebRequestAsyncOperation operation = request.SendWebRequest();
        while (!operation.isDone)
        {
            // TrySync runs on the main thread; short blocking wait is acceptable for menu sync.
        }

        if (request.result != UnityWebRequest.Result.Success)
        {
            if (!string.IsNullOrEmpty(request.error))
            {
                Debug.LogWarning("HttpStatsSyncService: " + request.error);
            }

            return false;
        }

        long code = request.responseCode;
        return code >= 200 && code < 300;
    }
}
