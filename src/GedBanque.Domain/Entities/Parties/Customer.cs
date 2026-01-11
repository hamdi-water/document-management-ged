using GedBanque.Domain.Common;

namespace GedBanque.Domain.Entities.Parties;

public sealed class Customer : AuditableEntity
{
    public string Cif { get; set; } = string.Empty; // unique bank customer id
    public string Cin { get; set; } = string.Empty; // national id number (Tunisia)

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public DateOnly? BirthDate { get; set; }
    public string? Nationality { get; set; }

    public string? Email { get; set; }
    public string? Phone { get; set; }

    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }

    public string? RiskLevel { get; set; } // Low/Med/High (simple string for now)
}
