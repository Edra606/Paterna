using System.Text.Json.Serialization;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Pharmacies;

public record PharmacyResponse
{
    public PharmacyResponse(Pharmacy pharmacy)
    {
        LicenseId = pharmacy.LicenseId;
        UserId = pharmacy.UserId;
        Name = pharmacy.Name;
        BusinessNumber = pharmacy.BusinessNumber;
        Logo = pharmacy.Logo;
        Location = pharmacy.Location;
        CreatedAt = pharmacy.CreatedAt;
        UpdatedAt = pharmacy.UpdatedAt;
    }

    public int LicenseId { get; }

    public int? UserId { get; }

    public string Name { get; }

    public string BusinessNumber { get; }

    public string? Logo { get; }

    public string Location { get; }

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; }

    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; }
}
