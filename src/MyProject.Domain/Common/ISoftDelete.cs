namespace MyProject.Domain.Common;

/// <summary>
/// Opt-in soft delete. Entities implementing this interface are never physically removed:
/// a delete is converted into an update, and a global query filter hides deleted rows.
/// </summary>
public interface ISoftDelete
{
    bool IsDeleted { get; }

    DateTime? DeletedAt { get; }

    string? DeletedBy { get; }

    void MarkAsDeleted(DateTime deletedAt, string? deletedBy);

    void Restore();
}
