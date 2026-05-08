using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace MesterX.Infrastructure.Data;

// ══════════════════════════════════════════════════════════════════════════
//  READ QUERY PERFORMANCE HELPER
//  Enforces AsNoTracking on all read-only queries automatically
//  Add to DbContext via UseNoTrackingByDefault()
// ══════════════════════════════════════════════════════════════════════════

/// <summary>
/// Extension: configures DbContext to use NoTracking by default.
/// Write operations still work — tracking is opt-in for mutations.
/// Saves ~30% memory on read-heavy endpoints.
/// </summary>
public static class DbContextQueryExtensions
{
    /// <summary>
    /// Call this in OnConfiguring or after UseNpgsql() in Program.cs:
    ///   options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    /// This makes ALL queries AsNoTracking by default.
    /// For writes, use: _db.Entry(entity).State = EntityState.Modified;
    /// </summary>
    public static DbContextOptionsBuilder UseProductionDefaults(
        this DbContextOptionsBuilder opts)
    {
        return opts
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
            .EnableSensitiveDataLogging(false)
            .EnableDetailedErrors(false);
    }
}
