namespace GedBanque.Domain.Enums.Security;

[Flags]
public enum AclPermission
{
    None = 0,
    Read = 1,
    Download = 2,
    Write = 4,
    Share = 8,
    Delete = 16,
    Admin = 32
}
