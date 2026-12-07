using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyProject.Domain.Common;

namespace MyProject.Infrastructure.Persistence.Configurations;

/// <summary>
/// Shared mapping for key and audit columns. Inherit from it for every auditable entity
/// and call <c>base.Configure(builder)</c> first.
/// </summary>
public abstract class AuditableEntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : AuditableEntity
{
    private const int UserIdMaxLength = 450; // matches AspNetUsers.Id

    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();

        builder.Property(e => e.CreatedAt).IsRequired();
        builder.Property(e => e.CreatedBy).HasMaxLength(UserIdMaxLength);
        builder.Property(e => e.ModifiedBy).HasMaxLength(UserIdMaxLength);

        if (typeof(ISoftDelete).IsAssignableFrom(typeof(TEntity)))
        {
            builder.Property(nameof(ISoftDelete.IsDeleted)).HasDefaultValue(false);
            builder.Property(nameof(ISoftDelete.DeletedBy)).HasMaxLength(UserIdMaxLength);
        }
    }
}
