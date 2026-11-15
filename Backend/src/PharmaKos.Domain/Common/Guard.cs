using System.Net.Mail;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Domain.Common;

/// <summary>Checks that entities use to protect their own state.</summary>
public static class Guard
{
    public static string Required(string? value, string fieldName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ValidationException($"{fieldName} is required");
        }

        return MaxLength(value.Trim(), fieldName, maxLength);
    }

    public static string? Optional(string? value, string fieldName, int maxLength) =>
        string.IsNullOrWhiteSpace(value) ? null : MaxLength(value.Trim(), fieldName, maxLength);

    public static string Email(string? value)
    {
        var email = Required(value, "Email", 150);

        if (!MailAddress.TryCreate(email, out var address) || address.Address != email)
        {
            throw new ValidationException("Email is not valid");
        }

        return email;
    }

    public static int Positive(int? value, string fieldName)
    {
        if (value is not > 0)
        {
            throw new ValidationException($"{fieldName} must be a positive number");
        }

        return value.Value;
    }

    private static string MaxLength(string value, string fieldName, int maxLength)
    {
        if (value.Length > maxLength)
        {
            throw new ValidationException($"{fieldName} cannot be longer than {maxLength} characters");
        }

        return value;
    }
}
