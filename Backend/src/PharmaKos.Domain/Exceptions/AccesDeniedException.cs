namespace PharmaKos.Domain.Exceptions;

/// <summary>The user is signed in but may not do this.</summary>
public sealed class AccessDeniedException(string message) : PharmaKosException(message);
