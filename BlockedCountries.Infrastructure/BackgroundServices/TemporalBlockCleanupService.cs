using BlockedCountries.Application.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BlockedCountries.Infrastructure.BackgroundServices;

public class TemporalBlockCleanupService : BackgroundService
{
    private readonly ITemporalBlockStore _temporalBlockStore;
    private readonly ILogger<TemporalBlockCleanupService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromMinutes(5);

    public TemporalBlockCleanupService(
        ITemporalBlockStore temporalBlockStore,
        ILogger<TemporalBlockCleanupService> logger)
    {
        _temporalBlockStore = temporalBlockStore;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Temporal block cleanup service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(_interval, stoppingToken);

                var removed = await _temporalBlockStore.RemoveExpiredAsync();
                
                if (removed > 0)
                    _logger.LogInformation("Removed {Count} expired temporal blocks", removed);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing expired temporal blocks");
            }
        }

        _logger.LogInformation("Temporal block cleanup service stopped");
    }
}
