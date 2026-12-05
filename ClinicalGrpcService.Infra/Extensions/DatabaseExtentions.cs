using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ClinicalGrpcService.Infra.Extensions;

public static class DatabaseExtentions
{
    public static async Task InitialiseDatabaseAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();
    }

    /// <summary>
    /// Does the one-time database work at startup so that the first request does not have to.
    /// A failure is logged and does not stop the application from starting.
    /// </summary>
    public static async Task WarmUpDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("DatabaseWarmUp");

        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Builds the model, connects and runs a first query. Returns only true or false.
            await context.Patients.AsNoTracking().AnyAsync(timeout.Token);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Database warm-up failed; the first request will do this work instead.");
        }
    }
}
