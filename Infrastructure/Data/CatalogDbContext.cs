using Microsoft.EntityFrameworkCore;
using Platform.BuildingBlocks.Abstractions;
using Platform.Catalog.API.Infrastructure.Persistence.Models;
using Platform.Infrastructure.Data;
using System.Reflection;

namespace Platform.Catalog.API.Infrastructure.Data
{
    public class CatalogDbContext : BaseDbContext
    {
        public CatalogDbContext(DbContextOptions<CatalogDbContext> options, ICurrentUserProvider? currentUserProvider = null)
            : base(options, currentUserProvider)
        {
        }
        public DbSet<ProductModel> Products { get; set; }
        public DbSet<CategoryModel> Categories { get; set; }
        public DbSet<ProductMediaModel> ProductMedias { get; set; }
        public DbSet<ProductCoverImageModel> ProductCoverImages { get; set; }
        public DbSet<StockAdjustmentOperationModel> StockAdjustmentOperations { get; set; }
        public DbSet<OutboxMessageModel> OutboxMessages { get; set; }
        public DbSet<StockConsumerRetryMessageModel> StockConsumerRetryMessages { get; set; }
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<Enum>()
                .HaveConversion<string>();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            modelBuilder.Entity<StockAdjustmentOperationModel>()
                .HasIndex(x => x.OperationId)
                .IsUnique();
            modelBuilder.Entity<OutboxMessageModel>()
                .HasIndex(x => x.ProcessedAt);
            modelBuilder.Entity<OutboxMessageModel>()
                .HasIndex(x => x.NextRetryAt);
            modelBuilder.Entity<StockConsumerRetryMessageModel>()
                .HasIndex(x => x.NextAttemptAt);
            modelBuilder.Entity<StockConsumerRetryMessageModel>()
                .HasIndex(x => new { x.MessageId, x.ConsumerGroup })
                .IsUnique();
            modelBuilder.Entity<StockConsumerRetryMessageModel>()
                .Property(x => x.Payload)
                .HasColumnType("text");
        }
    }
}
