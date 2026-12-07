namespace MyProject.Domain.Common;

/// <summary>
/// Entity with audit columns. Values are populated automatically by the
/// persistence layer (AuditableEntityInterceptor) — never set them by hand.
/// </summary>
public abstract class AuditableEntity : BaseEntity
{
    /// <summary>UTC time the entity was first saved.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Id of the user who created the entity (null for system/anonymous).</summary>
    public string? CreatedBy { get; set; }

    /// <summary>UTC time of the last modification.</summary>
    public DateTime? ModifiedAt { get; set; }

    /// <summary>Id of the user who last modified the entity.</summary>
    public string? ModifiedBy { get; set; }
}
