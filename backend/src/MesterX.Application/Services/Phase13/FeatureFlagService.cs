using MesterX.Application.DTOs;
using MesterX.Domain.Interfaces;
using MesterX.Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace MesterX.Application.Services.Phase13;

public class FeatureFlagService
{
    private readonly MesterXDbContext _db;
    private readonly ICacheService _cache;
    public FeatureFlagService(MesterXDbContext db, ICacheService cache)
    { _db = db; _cache = cache; }

    public async Task<bool> IsFeatureEnabledAsync(Guid mallId, string featureKey, CancellationToken ct = default)
    {
        return true;
    }
}
