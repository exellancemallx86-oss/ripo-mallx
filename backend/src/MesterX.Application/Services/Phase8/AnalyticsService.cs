using MesterX.Application.DTOs;
using MesterX.Domain.Interfaces;
using MesterX.Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace MesterX.Application.Services.Phase8;

public class AnalyticsService
{
    private readonly MesterXDbContext _db;
    public AnalyticsService(MesterXDbContext db) => _db = db;

    public async Task<ApiResponse<DashboardDto>> GetDashboardAsync(Guid mallId, string period, CancellationToken ct = default)
    {
        return ApiResponse<DashboardDto>.Ok(new DashboardDto());
    }
}

public record DashboardDto
{
    public decimal TotalRevenue { get; init; }
}
