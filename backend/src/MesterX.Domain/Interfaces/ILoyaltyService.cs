namespace MesterX.Domain.Interfaces;

public interface ILoyaltyService
{
    Task EarnPointsAsync(Guid customerId, decimal amount, CancellationToken ct = default);
    Task ProcessExpiryAsync(CancellationToken ct = default);
}
