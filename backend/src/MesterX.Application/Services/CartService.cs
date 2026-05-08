using MesterX.Application.DTOs;
using MesterX.Domain.Interfaces;
using MesterX.Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace MesterX.Application.Services.Mall;

public class CartService
{
    private readonly MesterXDbContext _db;
    public CartService(MesterXDbContext db) => _db = db;

    public async Task<ApiResponse> AddToCartAsync(CancellationToken ct = default)
    {
        return ApiResponse.Ok();
    }
}
