namespace MesterX.Domain.Interfaces;

public interface IReferralService
{
    Task ProcessReferralAsync(Guid customerId, CancellationToken ct = default);
}
