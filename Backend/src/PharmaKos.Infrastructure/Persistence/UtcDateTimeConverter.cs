using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace PharmaKos.Infrastructure.Persistence;

/// <summary>MySQL does not store a time zone. All dates in this database are UTC.</summary>
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value,
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
