namespace MesterX.Domain.Interfaces;

public interface IRestaurantService
{
    Task ProcessOrderAsync(Guid storeOrderId, CancellationToken ct = default);
}
