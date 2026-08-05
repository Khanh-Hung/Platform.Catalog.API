using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Catalog.API.Application.Abstractions.Messaging;
using Catalog.API.Application.Abstractions.Stores;
using Catalog.API.Application.Features.Products.Services;
using Catalog.API.Consumers;
using Catalog.API.Infrastructure.Configurations;
using Catalog.API.Infrastructure.Constants;
using Catalog.API.Infrastructure.Integrations.Store;
using Catalog.API.Infrastructure.Messaging;
using Catalog.API.Infrastructure.Data;
using Catalog.API.Infrastructure.Outbox;
using Infrastructure.DependencyInjection;
using Infrastructure.Data;
using Messaging.DependencyInjection;
using Store.Grpc;
using SystemContext.DependencyInjection;

namespace Catalog.API.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddCatalogInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("CatalogDb");

        services.AddInfrastructure(configuration);
        services.AddSystemContext();

        services.AddDbContext<CatalogDbContext>(options =>
        {
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.MigrationsAssembly(typeof(CatalogDbContext).Assembly.FullName);
            });
        });

        services.AddScoped<BaseDbContext>(sp => sp.GetRequiredService<CatalogDbContext>());
        services.AddScoped<ProductApprovalService>();
        services.AddScoped<StockReservationService>();
        services.AddKafkaMessaging(configuration);
        services.AddOptions<StockReservedOptions>()
            .Bind(configuration.GetSection(ConfigurationSections.StockReservedMessaging))
            .Validate(options => !string.IsNullOrWhiteSpace(options.Topic), ConfigurationValidationMessages.StockReservedTopicRequired)
            .Validate(options => !string.IsNullOrWhiteSpace(options.DeadLetterTopic), ConfigurationValidationMessages.StockReservedDeadLetterTopicRequired)
            .Validate(options => options.MaxRetryCount is > 0, ConfigurationValidationMessages.StockReservedMaxRetryCountInvalid)
            .ValidateOnStart();
        services.AddOptions<StockReservationFailedOptions>()
            .Bind(configuration.GetSection(ConfigurationSections.StockReservationFailedMessaging))
            .Validate(options => !string.IsNullOrWhiteSpace(options.Topic), ConfigurationValidationMessages.StockReservationFailedTopicRequired)
            .Validate(options => !string.IsNullOrWhiteSpace(options.DeadLetterTopic), ConfigurationValidationMessages.StockReservationFailedDeadLetterTopicRequired)
            .Validate(options => options.MaxRetryCount is > 0, ConfigurationValidationMessages.StockReservationFailedMaxRetryCountInvalid)
            .ValidateOnStart();
        services.AddOptions<StockReleasedOptions>()
            .Bind(configuration.GetSection(ConfigurationSections.StockReleasedMessaging))
            .Validate(options => !string.IsNullOrWhiteSpace(options.Topic), ConfigurationValidationMessages.StockReleasedTopicRequired)
            .Validate(options => !string.IsNullOrWhiteSpace(options.DeadLetterTopic), ConfigurationValidationMessages.StockReleasedDeadLetterTopicRequired)
            .Validate(options => options.MaxRetryCount is > 0, ConfigurationValidationMessages.StockReleasedMaxRetryCountInvalid)
            .ValidateOnStart();
        services.AddOptions<OutboxProcessingOptions>()
            .Bind(configuration.GetSection(ConfigurationSections.OutboxProcessing))
            .Validate(options => options.DispatchIntervalSeconds is > 0, ConfigurationValidationMessages.OutboxDispatchIntervalInvalid)
            .Validate(options => options.BaseRetryDelaySeconds is > 0, ConfigurationValidationMessages.OutboxBaseRetryDelayInvalid)
            .Validate(options => options.MaxRetryDelaySeconds is > 0, ConfigurationValidationMessages.OutboxMaxRetryDelayInvalid)
            .Validate(options => options.MaxRetryDelaySeconds >= options.BaseRetryDelaySeconds, ConfigurationValidationMessages.OutboxRetryDelayRangeInvalid)
            .Validate(options => options.CleanupIntervalMinutes is > 0, ConfigurationValidationMessages.OutboxCleanupIntervalInvalid)
            .Validate(options => options.ProcessedRetentionDays is > 0, ConfigurationValidationMessages.OutboxProcessedRetentionInvalid)
            .Validate(options => options.CleanupBatchSize is > 0, ConfigurationValidationMessages.OutboxCleanupBatchSizeInvalid)
            .ValidateOnStart();
        services.AddScoped<ICatalogOutboxWriter, CatalogOutboxWriter>();
        services.AddScoped<StockSagaResultPublisher>();
        
        services.AddOptions<StoreClientOptions>()
            .Bind(configuration.GetSection("Integrations:Store"))
            .Validate(options => !string.IsNullOrWhiteSpace(options.Address), "Integrations:Store:Address is required.")
            .ValidateOnStart();
        services.AddGrpcClient<StoreIntegration.StoreIntegrationClient>((sp, options) =>
        {
            var storeOptions = sp.GetRequiredService<IOptions<StoreClientOptions>>().Value;
            options.Address = new Uri(storeOptions.Address);
        });
        services.AddScoped<IStoreReadService, GrpcStoreReadService>();
        services.AddScoped<IStorePolicyService, GrpcStorePolicyService>();
        var stockReservationSection = configuration.GetSection(ConfigurationSections.StockReservationMessaging);
        services.AddOptions<StockReservationConsumerOptions>()
            .Bind(stockReservationSection);
        var stockReservationOptions = stockReservationSection.Get<StockReservationConsumerOptions>();
        if (stockReservationOptions?.Enabled == true)
        {
            services.AddOptions<StockReservationConsumerOptions>()
                .Bind(stockReservationSection)
                .Validate(options => !string.IsNullOrWhiteSpace(options.Topic), ConfigurationValidationMessages.StockReservationTopicRequired)
                .Validate(options => !string.IsNullOrWhiteSpace(options.DeadLetterTopic), ConfigurationValidationMessages.StockReservationDeadLetterTopicRequired)
                .Validate(options => !string.IsNullOrWhiteSpace(options.GroupId), ConfigurationValidationMessages.StockReservationGroupIdRequired)
                .Validate(options => options.MaxRetryCount is > 0, ConfigurationValidationMessages.StockReservationMaxRetryCountInvalid)
                .Validate(options => options.BaseRetryDelaySeconds is > 0, ConfigurationValidationMessages.StockReservationBaseRetryDelayInvalid)
                .Validate(options => options.MaxRetryDelaySeconds is > 0, ConfigurationValidationMessages.StockReservationMaxRetryDelayInvalid)
                .Validate(options => options.MaxRetryDelaySeconds >= options.BaseRetryDelaySeconds, ConfigurationValidationMessages.StockReservationRetryDelayRangeInvalid)
                .ValidateOnStart();
            services.AddHostedService<StockReservationRequestedConsumerService>();
        }
        services.AddOptions<StockReleaseConsumerOptions>()
            .Bind(configuration.GetSection(ConfigurationSections.StockReleaseMessaging))
            .Validate(options => !string.IsNullOrWhiteSpace(options.Topic), ConfigurationValidationMessages.StockReleaseTopicRequired)
            .Validate(options => !string.IsNullOrWhiteSpace(options.DeadLetterTopic), ConfigurationValidationMessages.StockReleaseDeadLetterTopicRequired)
            .Validate(options => !string.IsNullOrWhiteSpace(options.GroupId), ConfigurationValidationMessages.StockReleaseGroupIdRequired)
            .Validate(options => options.MaxRetryCount is > 0, ConfigurationValidationMessages.StockReleaseMaxRetryCountInvalid)
            .Validate(options => options.BaseRetryDelaySeconds is > 0, ConfigurationValidationMessages.StockReleaseBaseRetryDelayInvalid)
            .Validate(options => options.MaxRetryDelaySeconds is > 0, ConfigurationValidationMessages.StockReleaseMaxRetryDelayInvalid)
            .Validate(options => options.MaxRetryDelaySeconds >= options.BaseRetryDelaySeconds, ConfigurationValidationMessages.StockReleaseRetryDelayRangeInvalid)
            .ValidateOnStart();
        services.AddHostedService<StockReleaseRequestedConsumerService>();
        services.AddHostedService<CatalogOutboxDispatcher>();
        services.AddHostedService<OutboxCleanupService>();

        return services;
    }
}
