namespace EtfSA.Core.Models.Infrastructure;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

/// <summary>
/// Base database context with common functionality.
/// </summary>
public abstract class BaseDbContext : DbContext
{
  private readonly ICurrentUserService? currentUserService;

  /// <summary>
  /// Initializes a new instance of the <see cref="BaseDbContext"/> class.
  /// </summary>
  /// <param name="options">The database context options.</param>
  /// <param name="currentUserService">The current user service.</param>
  protected BaseDbContext(
    DbContextOptions options,
    ICurrentUserService? currentUserService = null) : base(options)
  {
    this.currentUserService = currentUserService;
  }

  /// <inheritdoc/>
  public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
  {
    ApplyAuditInformation();
    ApplySoftDelete();
    return await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public override int SaveChanges()
  {
    ApplyAuditInformation();
    ApplySoftDelete();
    return base.SaveChanges();
  }

  /// <summary>
  /// Applies changes to an entity based on its tracking state.
  /// </summary>
  /// <typeparam name="T">The entity type.</typeparam>
  /// <param name="entity">The entity to apply changes to.</param>
  public void ApplyChanges<T>(T entity) where T : class
  {
    if (entity is ITrackable trackable)
    {
      Entry(entity).State = trackable.TrackingState switch
      {
        TrackingState.Added => EntityState.Added,
        TrackingState.Modified => EntityState.Modified,
        TrackingState.Deleted => EntityState.Deleted,
        _ => EntityState.Unchanged
      };
    }
  }

  /// <summary>
  /// Accepts changes on an entity by resetting its tracking state.
  /// </summary>
  /// <typeparam name="T">The entity type.</typeparam>
  /// <param name="entity">The entity to accept changes on.</param>
  public void AcceptChanges<T>(T entity) where T : class
  {
    if (entity is ITrackable trackable)
    {
      trackable.TrackingState = TrackingState.Unchanged;
    }
  }

  private void ApplyAuditInformation()
  {
    var userId = this.currentUserService?.GetCurrentUserId() ?? 0;
    var now = DateTime.UtcNow;

    foreach (var entry in ChangeTracker.Entries())
    {
      if (entry.State == EntityState.Added)
      {
        if (entry.Entity is IAuditTrailEntity auditEntity)
        {
          auditEntity.CreatedBy = userId;
          auditEntity.CreatedOn = now;
          auditEntity.ModifiedBy = userId;
          auditEntity.ModifiedOn = now;
        }
        else if (entry.Entity is ITemporalEntity temporalEntity)
        {
          temporalEntity.ModifiedBy = userId;
          temporalEntity.ModifiedOn = now;
        }
      }
      else if (entry.State == EntityState.Modified)
      {
        if (entry.Entity is ITemporalEntity temporalEntity)
        {
          temporalEntity.ModifiedBy = userId;
          temporalEntity.ModifiedOn = now;
        }

        // Prevent modification of created audit fields
        if (entry.Entity is IAuditTrailEntity)
        {
          entry.Property(nameof(IAuditTrailEntity.CreatedBy)).IsModified = false;
          entry.Property(nameof(IAuditTrailEntity.CreatedOn)).IsModified = false;
        }
      }
    }
  }

  private void ApplySoftDelete()
  {
    var userId = this.currentUserService?.GetCurrentUserId() ?? 0;
    var now = DateTime.UtcNow;

    foreach (var entry in ChangeTracker.Entries<ISoftDeleteEntity>())
    {
      if (entry.State == EntityState.Deleted)
      {
        entry.State = EntityState.Modified;
        entry.Entity.IsDeleted = true;
        entry.Entity.DeletedBy = userId;
        entry.Entity.DeletedOn = now;
      }
    }
  }

  /// <inheritdoc/>
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // Apply soft delete filter globally
    foreach (var entityType in modelBuilder.Model.GetEntityTypes())
    {
      if (typeof(ISoftDeleteEntity).IsAssignableFrom(entityType.ClrType))
      {
        var parameter = System.Linq.Expressions.Expression.Parameter(entityType.ClrType, "e");
        var property = System.Linq.Expressions.Expression.Property(
          parameter,
          nameof(ISoftDeleteEntity.IsDeleted));
        var constant = System.Linq.Expressions.Expression.Constant(false);
        var comparison = System.Linq.Expressions.Expression.Equal(property, constant);
        var lambda = System.Linq.Expressions.Expression.Lambda(comparison, parameter);

        modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
      }
    }
  }
}
