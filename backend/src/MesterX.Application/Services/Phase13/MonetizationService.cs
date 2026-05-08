using MesterX.Application.DTOs;
using MesterX.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace MesterX.Application.Services.Phase13;

public class MonetizationService
{
    private readonly MesterXDbContext _db;
    public MonetizationService(MesterXDbContext db) => _db = db;

    public async Task<ApiResponse> ProcessPaymentAsync(CancellationToken ct = default)
    {
        return ApiResponse.Ok();
    }
}
