using MesterX.Application.DTOs;
using MesterX.Domain.Interfaces;
using MesterX.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MesterX.Application.Services.Phase6;

public class MallMapService
{
    private readonly MesterXDbContext _db;
    public MallMapService(MesterXDbContext db) => _db = db;

    public async Task<ApiResponse<List<FloorDto>>> GetMallMapAsync(Guid mallId, CancellationToken ct = default)
    {
        return ApiResponse<List<FloorDto>>.Ok(new List<FloorDto>());
    }
}

public record FloorDto
{
    public Guid Id { get; init; }
}
