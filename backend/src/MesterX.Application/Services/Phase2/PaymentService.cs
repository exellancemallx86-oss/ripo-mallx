using MesterX.Application.DTOs;
using MesterX.Domain.Entities.Mall;
using MesterX.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MesterX.Application.Services.Phase2;

public interface IPaymentService
{
    Task<ApiResponse> ProcessPaymentAsync(Guid orderId, CancellationToken ct = default);
}

public class PaymentService : IPaymentService
{
    private readonly MesterXDbContext _db;
    public PaymentService(MesterXDbContext db) => _db = db;

    public async Task<ApiResponse> ProcessPaymentAsync(Guid orderId, CancellationToken ct = default)
    {
        return ApiResponse.Ok();
    }
}
