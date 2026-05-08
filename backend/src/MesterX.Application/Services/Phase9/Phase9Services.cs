using MesterX.Application.DTOs;
using MesterX.Domain.Interfaces;
using MesterX.Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace MesterX.Application.Services.Phase9;

public class Phase9Services
{
    private readonly MesterXDbContext _db;
    public Phase9Services(MesterXDbContext db) => _db = db;

    public async Task<ApiResponse> ProcessReferralAsync(Guid customerId, string code, CancellationToken ct = default)
    {
        return ApiResponse.Ok();
    }
}

public class ReferralUse
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ReferrerId { get; set; }
    public Guid RefereeId { get; set; }
    public bool ReferrerRewarded { get; set; }
}
