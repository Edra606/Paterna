namespace PharmaKos.Domain.Exceptions;

/// <summary>The change clashes with data that already exists.</summary>
public sealed class ConflictException(string message) : PharmaKosException(message);
