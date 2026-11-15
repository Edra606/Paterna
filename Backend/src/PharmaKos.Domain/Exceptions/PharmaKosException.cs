namespace PharmaKos.Domain.Exceptions;

/// <summary>
/// Base class for every expected error. The API turns each subclass into an HTTP status code.
/// </summary>
public abstract class PharmaKosException(string message) : Exception(message);
