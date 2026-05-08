using System.Security.Claims;
using MesterX.Infrastructure.Data;
using MesterX.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace MesterX.Hubs;

[Authorize]
public class OrderTrackingHub : Hub
{
    private readonly MesterXDbContext _db;
    private readonly ICacheService    _cache;

    public OrderTrackingHub(MesterXDbContext db, ICacheService cache)
    { _db = db; _cache = cache; }

    public async Task JoinOrder(string orderId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"order-{orderId}");
    }
}

public class HubNotifier : IHubNotifier
{
    private readonly IHubContext<OrderTrackingHub> _orderHub;

    public HubNotifier(IHubContext<OrderTrackingHub> orderHub)
        => _orderHub = orderHub;

    public async Task NotifyOrderStatusChangedAsync(Guid mallOrderId, string status, CancellationToken ct = default)
    {
        await _orderHub.Clients.Group($"order-{mallOrderId}")
            .SendAsync("OrderStatusChanged", new { mallOrderId, status }, ct);
    }

    public async Task NotifyDriverAssignedAsync(Guid mallOrderId, Guid driverId, CancellationToken ct = default)
    {
        await _orderHub.Clients.Group($"order-{mallOrderId}")
            .SendAsync("DriverAssigned", new { mallOrderId, driverId }, ct);
    }

    public async Task NotifyDriverLocationUpdatedAsync(Guid driverId, double lat, double lon, CancellationToken ct = default)
    {
        await _orderHub.Clients.All.SendAsync("DriverLocationUpdated", new { driverId, lat, lon }, ct);
    }
}
