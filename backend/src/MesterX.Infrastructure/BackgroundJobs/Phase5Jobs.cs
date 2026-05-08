using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MesterX.Infrastructure.BackgroundJobs;

public class Phase5Jobs : BackgroundService
{
    private readonly ILogger<Phase5Jobs> _log;

    public Phase5Jobs(ILogger<Phase5Jobs> log)
    { _log = log; }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        _log.LogInformation("Phase 5 Jobs started");
        await Task.CompletedTask;
    }
}
