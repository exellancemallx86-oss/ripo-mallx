namespace MesterX.Domain.Interfaces;

public interface IWhatsappService
{
    Task SendMessageAsync(string phone, string message, CancellationToken ct = default);
}
