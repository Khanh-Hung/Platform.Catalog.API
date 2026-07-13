using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Platform.BuildingBlocks.DateTimes;
using Platform.Catalog.API.Infrastructure.Configurations;
using Platform.Catalog.API.Infrastructure.Data;

namespace Platform.Catalog.API.Infrastructure.Outbox;

public sealed class OutboxCleanupService : BackgroundService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly OutboxProcessingOptions _options;
    private readonly ILogger<OutboxCleanupService> _logger;

    public OutboxCleanupService(
        IServiceScopeFactory serviceScopeFactory,
        IOptions<OutboxProcessingOptions> options,
        ILogger<OutboxCleanupService> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CleanupAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Catalog outbox cleanup failed.");
            }

            await Task.Delay(TimeSpan.FromMinutes(_options.CleanupIntervalMinutes.GetValueOrDefault()), stoppingToken);
        }
    }

    private async Task CleanupAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();

        var cutoff = Clock.Now.AddDays(-_options.ProcessedRetentionDays.GetValueOrDefault());
        var batchSize = _options.CleanupBatchSize.GetValueOrDefault();
        var ids = await dbContext.OutboxMessages
            .Where(x => x.ProcessedAt != null && x.ProcessedAt <= cutoff)
            .OrderBy(x => x.ProcessedAt)
            .Select(x => x.Id)
            .Take(batchSize)
            .ToListAsync(cancellationToken);

        if (ids.Count == 0)
            return;

        await dbContext.OutboxMessages
            .Where(x => ids.Contains(x.Id))
            .ExecuteDeleteAsync(cancellationToken);
    }
}
