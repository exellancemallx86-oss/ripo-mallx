using MesterX.Application.DTOs;
using MesterX.Domain.Entities.Mall;
using MesterX.Domain.Interfaces;
using MesterX.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MesterX.Application.Services.Phase6;

public class StoreBrowsingService
{
    private readonly MesterXDbContext _db;
    private readonly ICacheService    _cache;
    private readonly IHubNotifier     _hub;
    private readonly ILogger<StoreBrowsingService> _log;

    public StoreBrowsingService(MesterXDbContext db, ICacheService cache,
        IHubNotifier hub, ILogger<StoreBrowsingService> log)
    { _db = db; _cache = cache; _hub = hub; _log = log; }

    public async Task<ApiResponse<MallHomeDto>> GetMallHomeAsync(
        Guid mallId, Guid? customerId, CancellationToken ct = default)
    {
        return await _cache.GetOrSetAsync(CacheKeys.MallInfo(mallId), async () =>
        {
            var mall = await _db.Malls.AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == mallId && m.IsActive, ct);
            if (mall == null) return ApiResponse<MallHomeDto>.Fail("المول غير موجود.");
            
            return ApiResponse<MallHomeDto>.Ok(new MallHomeDto { 
                Mall = new MallInfoDto { Id = mall.Id, Name = mall.Name } 
            });
        });
    }
}

public record MallHomeDto
{
    public MallInfoDto Mall { get; init; } = null!;
}

public record MallInfoDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
}
