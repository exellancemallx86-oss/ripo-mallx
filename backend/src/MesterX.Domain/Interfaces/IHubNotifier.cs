namespace MesterX.Domain.Interfaces;

public interface IHubNotifier
{
    Task NotifyOrderStatusChangedAsync(Guid mallOrderId, string status, CancellationToken ct = default);
    Task NotifyDriverAssignedAsync(Guid mallOrderId, Guid driverId, CancellationToken ct = default);
    Task NotifyDriverLocationUpdatedAsync(Guid driverId, double lat, double lon, CancellationToken ct = default);
}
