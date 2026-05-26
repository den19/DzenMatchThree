using System.Collections.Generic;

public interface IGameStatsSyncService
{
    bool HealthCheck();
    bool UploadEvents(IReadOnlyList<StatsSyncEvent> events);
}
