namespace PharmaKos.Domain.Exceptions;

/// <summary>The submitted data is missing or invalid.</summary>
public sealed class ValidationException(string message) : PharmaKosException(message);
