using GedBanque.Domain.Common;

namespace GedBanque.Domain.Entities.Identity;

public sealed class UserProfile : AuditableEntity
{
    public string KeycloakSubject { get; set; } = string.Empty; // sub (unique)
    public string UserName { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string Locale { get; set; } = "fr";

    public Guid? AgencyId { get; set; }
    public Guid? BranchId { get; set; }
}
