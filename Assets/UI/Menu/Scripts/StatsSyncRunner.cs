using UnityEngine;

/// <summary>
/// Keeps stats sync attempts alive across scenes on the persistent GameManager object.
/// </summary>
public class StatsSyncRunner : MonoBehaviour
{
    void OnEnable()
    {
        StatsSyncCoordinator.TrySync();
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (!pauseStatus)
        {
            StatsSyncCoordinator.TrySync();
        }
    }
}
