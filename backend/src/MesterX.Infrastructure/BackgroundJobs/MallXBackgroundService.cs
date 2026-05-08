using MesterX.Domain.Entities.Phase4;
using MesterX.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MesterX.Domain.Interfaces;
using MesterX.Domain.Entities.Mall;

namespace MesterX.Infrastructure.BackgroundJobs;

public class MallXBackgroundService : BackgroundService
{
    private readonly IServiceProvider _sp;
    private readonly ILogger<MallXBackgroundService> _log;

    private static readonly TimeSpan ANALYTICS_INTERVAL     = TimeSpan.FromHours(1);
    private static readonly TimeSpan LOYALTY_EXPIRY_INTERVAL = TimeSpan.FromHours(24);
    private static readonly TimeSpan CAMPAIGN_CHECK_INTERVAL = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan FLASH_SALE_INTERVAL    = TimeSpan.FromMinutes(1);

    private DateTime _lastAnalytics     = DateTime.MinValue;
    private DateTime _lastLoyaltyExpiry = DateTime.MinValue;
    private DateTime _lastCampaignCheck = DateTime.MinValue;
    private DateTime _lastFlashCheck    = DateTime.MinValue;

    public MallXBackgroundService(IServiceProvider sp, ILogger<MallXBackgroundService> log)
    { _sp = sp; _log = log; }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        _log.LogInformation("🚀 MallX Background Service started");

        while (!ct.IsCancellationRequested)
        {
            var now = DateTime.UtcNow;

            if (now - _lastFlashCheck >= FLASH_SALE_INTERVAL)
            {
                await RunSafeAsync("FlashSaleExpiry", ProcessFlashSaleExpiryAsync, ct);
                _lastFlashCheck = now;
            }

            await Task.Delay(TimeSpan.FromSeconds(30), ct);
        }
    }

    private async Task ProcessFlashSaleExpiryAsync(CancellationToken ct)
    {
        using var scope = _sp.CreateScope();
        var db          = scope.ServiceProvider.GetRequiredService<MesterXDbContext>();
        
        var count = await db.Set<FlashSale>()
            .Where(f => f.IsActive && f.EndsAt < DateTime.UtcNow)
            .ExecuteUpdateAsync(s =>
                s.SetProperty(f => f.IsActive, false), ct);

        if (count > 0)
        {
            _log.LogInformation("Expired {Count} flash sales", count);
        }
    }

    private async Task RunSafeAsync(string jobName,
        Func<CancellationToken, Task> job, CancellationToken ct)
    {
        try
        {
            _log.LogDebug("⚙️ Running job: {Job}", jobName);
            await job(ct);
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            _log.LogError(ex, "❌ Background job failed: {Job}", jobName);
        }
    }
}
