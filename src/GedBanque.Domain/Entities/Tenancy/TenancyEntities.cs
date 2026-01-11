using GedBanque.Domain.Common;

namespace GedBanque.Domain.Entities.Tenancy;

public sealed class Bank : AuditableEntity
{
    public string Code { get; set; } = string.Empty; // e.g. STB
    public string Name { get; set; } = string.Empty;
}

public sealed class Agency : AuditableEntity
{
    public Guid BankId { get; set; }
    public string Code { get; set; } = string.Empty; // agency code
    public string Name { get; set; } = string.Empty;
}

public sealed class Branch : AuditableEntity
{
    public Guid AgencyId { get; set; }
    public string Code { get; set; } = string.Empty; // branch code
    public string Name { get; set; } = string.Empty;
}
