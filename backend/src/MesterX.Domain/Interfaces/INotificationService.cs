namespace MesterX.Domain.Interfaces;

public interface INotificationService
{
    Task SendAsync(Guid customerId, string title, string body, CancellationToken ct = default);
}
