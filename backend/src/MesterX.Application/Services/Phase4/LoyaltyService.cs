using MesterX.Application.DTOs;
using MesterX.Domain.Interfaces;
using MesterX.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MesterX.Application.Services.Phase4;

public class LoyaltyService : ILoyaltyService
{
    private readonly MesterXDbContext _db;
    public LoyaltyService(MesterXDbContext db) => _db = db;

    public async Task EarnPointsAsync(Guid customerId, decimal amount, CancellationToken ct = default)
    {
        await Task.CompletedTask;
    }

    public async Task ProcessExpiryAsync(CancellationToken ct = default)
    {
        await Task.CompletedTask;
    }

    public async Task AwardBonusAsync(Guid customerId, Guid mallId, string source, int points, string desc, CancellationToken ct = default)
    {
        await Task.CompletedTask;
    }
}
