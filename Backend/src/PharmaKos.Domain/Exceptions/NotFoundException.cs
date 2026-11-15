namespace PharmaKos.Domain.Exceptions;

/// <summary>The requested record does not exist.</summary>
public sealed class NotFoundException(string message) : PharmaKosException(message);
