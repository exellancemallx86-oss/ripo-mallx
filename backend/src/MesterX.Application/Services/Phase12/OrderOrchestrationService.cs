using MesterX.Application.DTOs;
using MesterX.Domain.Interfaces;
using MesterX.Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace MesterX.Application.Services.Phase12;

public interface IOrderOrchestrationService
{
    Task OnOrderStatusChangedAsync(Guid mallOrderId, string newStatus, CancellationToken ct = default);
}

public class OrderOrchestrationService : IOrderOrchestrationService
{
    private readonly MesterXDbContext _db;
    public OrderOrchestrationService(MesterXDbContext db) => _db = db;

    public async Task OnOrderStatusChangedAsync(Guid mallOrderId, string newStatus, CancellationToken ct = default)
    {
        await Task.CompletedTask;
    }
}
