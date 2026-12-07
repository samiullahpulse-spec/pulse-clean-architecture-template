using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MyProject.Infrastructure.Persistence.Context;

/// <summary>
/// All <see cref="DateTime"/> values are stored as UTC. SQL Server's datetime2 does not keep
/// <see cref="DateTimeKind"/>, so values read back are re-tagged as UTC (serialized with "Z").
/// </summary>
public sealed class UtcDateTimeConverter()
    : ValueConverter<DateTime, DateTime>(
        v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
        v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
