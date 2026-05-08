using MesterX.Application.DTOs;
using MesterX.Application.DTOs.Mall;
using MesterX.Domain.Entities.Mall;
using MesterX.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace MesterX.Application.Services.Mall;

public interface IMallCustomerAuthService
{
    Task<ApiResponse<CustomerAuthResponse>> RegisterAsync(CustomerRegisterRequest req, string ip, CancellationToken ct = default);
}

public class MallCustomerAuthService : IMallCustomerAuthService
{
    private readonly MesterXDbContext _db;
    public MallCustomerAuthService(MesterXDbContext db) => _db = db;

    public async Task<ApiResponse<CustomerAuthResponse>> RegisterAsync(CustomerRegisterRequest req, string ip, CancellationToken ct = default)
    {
        return ApiResponse<CustomerAuthResponse>.Ok(new CustomerAuthResponse());
    }
}

public record CustomerAuthResponse
{
    public string Token { get; init; } = string.Empty;
}
