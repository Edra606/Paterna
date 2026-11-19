namespace PharmaKos.Application.Users;

public record RegisterUserRequest
{
    public string? FirstName { get; init; }

    public string? LastName { get; init; }

    public string? Email { get; init; }

    public string? Password { get; init; }
}

public record LoginRequest
{
    public string? Email { get; init; }

    public string? Password { get; init; }
}

public record UpdateUserRequest
{
    public string? FirstName { get; init; }

    public string? LastName { get; init; }

    public string? Email { get; init; }
}
