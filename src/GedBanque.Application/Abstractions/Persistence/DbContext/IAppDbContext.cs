using GedBanque.Domain.Entities.Audit.Core;
using GedBanque.Domain.Entities.Cases.Core;
using GedBanque.Domain.Entities.Documents.Core;
using GedBanque.Domain.Entities.Documents.Versions;
using Microsoft.EntityFrameworkCore;

namespace GedBanque.Application.Abstractions.Persistence.DbContext;

public interface IAppDbContext
{
    DbSet<CaseFile> CaseFiles { get; }
    DbSet<Document> Documents { get; }
    DbSet<DocumentVersion> DocumentVersions { get; }
    DbSet<AuditEvent> AuditEvents { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
