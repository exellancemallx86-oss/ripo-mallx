using MesterX.Application.DTOs;
using MesterX.Domain.Interfaces;
using MesterX.Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace MesterX.Application.Services.Mall;

public class MallOrderService
{
    private readonly MesterXDbContext _db;
    public MallOrderService(MesterXDbContext db) => _db = db;

    public async Task<ApiResponse> CreateOrderAsync(CancellationToken ct = default)
    {
        return ApiResponse.Ok();
    }
}
