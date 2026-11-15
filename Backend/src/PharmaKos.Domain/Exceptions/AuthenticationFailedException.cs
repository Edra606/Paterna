namespace PharmaKos.Domain.Exceptions;

/// <summary>The user could not be identified.</summary>
public sealed class AuthenticationFailedException(string message) : PharmaKosException(message);
