using corr.integration.infra.model;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.context;

public class IntgDbContext : DbContext
{
    public IntgDbContext()
    {
    }

    public IntgDbContext(DbContextOptions<IntgDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DbEventListener>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasMany(e => e.EventScanStatus)
                .WithOne(e => e.EventListener)
                .HasForeignKey(e => e.EventListenerId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.EventName, e.EntityName, e.Destination })
              .IsUnique()
              .HasDatabaseName("IX_Unique_EventEntityDestination");

            entity.HasOne(e => e.EventListenerConfig)
                .WithOne(e => e.EventListener)
                .HasForeignKey<DbEventListenerConfig>(e => e.EventListenerId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.EventTargets)
                .WithOne(e => e.EventListener)
                .HasForeignKey(e => e.EventListenerId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.IntegrationMessages)
                .WithOne(e => e.EventListener)
                .HasForeignKey(e => e.EventListenerId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.EventListenerQueries)
                .WithOne(e => e.EventListener)
                .HasForeignKey(e => e.EventListenerId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<DbImportEventListener>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasMany(e => e.ImportEventHandlers)
                .WithOne(e => e.ImportEventListener)
                .HasForeignKey(e => e.ImportEventListenerId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<DbImportEventHandler>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasMany(e => e.ImportEventHandlerStatuses)
                .WithOne(e => e.ImportEventHandler)
                .HasForeignKey(e => e.ImportEventHandlerId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(e => e.AcknowledgementMessages)
                .WithOne(e => e.ImportEventHandler)
                .HasForeignKey(e => e.ImportEventHandlerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

    }

    public override int SaveChanges()
    {
        SetCreatedModifiedBy();
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetCreatedModifiedBy();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void SetCreatedModifiedBy()
    {
        var user = "system"; // GET ACTUAL USER HERE
        if (!string.IsNullOrEmpty(user))
        {
            foreach (var entry in ChangeTracker.Entries().Where(e => e.State == EntityState.Added))
            {
                // use reflection and get created_by property
                var property = entry.Entity.GetType().GetProperty("CreatedBy");
                if (property != null)
                {
                    property.SetValue(entry.Entity, user);
                }
                property = entry.Entity.GetType().GetProperty("CDate");
                if (property != null)
                {
                    property.SetValue(entry.Entity, DateTime.UtcNow);
                }
            }
            foreach (var entry in ChangeTracker.Entries().Where(e => e.State == EntityState.Modified))
            {
                // use reflection and get created_by property
                var property = entry.Entity.GetType().GetProperty("ModifiedBy");
                // var property = entry.Property("ModifiedBy");
                if (property != null)
                {
                    property.SetValue(entry.Entity, user);
                }
                property = entry.Entity.GetType().GetProperty("MDate");
                if (property != null)
                {
                    property.SetValue(entry.Entity, DateTime.UtcNow);
                }
            }
        }
    }


    public DbSet<DbIntegrationMessage> IntegrationMessage { get; set; }
    public DbSet<DbEventListener> EventListener { get; set; }
    public DbSet<DbEventListenerStatus> EventListenerStatus { get; set; }
    public DbSet<DbEventListenerConfig> EventListenerConfig { get; set; }
    public DbSet<DbAcknoledgementMessage> AcknoledgementMessages { get; set; }
    public DbSet<DbEventListenerQuery> EventListenerQuery { get; set; }
    public DbSet<DbAppConfig> AppConfig { get; set; }
    public DbSet<DbEventTarget> EventTarget { get; set; }
    public DbSet<DbTopicMap> TopicMap { get; set; }
    public DbSet<DbImportEventListener> ImportEventListener { get; set; }
    public DbSet<DbImportEventHandler> ImportEventHandler { get; set; }
    public DbSet<DbImportEventHandlerStatus> ImportEventHandlerStatus { get; set; }
    public DbSet<DbImportIntegrationMessage> ImportIntegrationMessage { get; set; }
    public DbSet<DbReloadListenerEvent> ReloadListenerEvent { get; set; }
    public DbSet<DbAppVersion> AppVersion { get; set; }
}