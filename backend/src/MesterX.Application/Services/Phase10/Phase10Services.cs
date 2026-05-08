using MesterX.Application.DTOs;
using MesterX.Domain.Interfaces;
using MesterX.Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace MesterX.Application.Services.Phase10;

public class Phase10Services
{
    private readonly MesterXDbContext _db;
    public Phase10Services(MesterXDbContext db) => _db = db;

    public async Task<ApiResponse> ProcessPhase10Async(CancellationToken ct = default)
    {
        return ApiResponse.Ok();
    }
}
