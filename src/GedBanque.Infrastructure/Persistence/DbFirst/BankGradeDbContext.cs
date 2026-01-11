using System;
using System.Collections.Generic;
using GedBanque.Infrastructure.Persistence.DbFirst.Entities;
using Microsoft.EntityFrameworkCore;

namespace GedBanque.Infrastructure.Persistence.DbFirst;

public partial class BankGradeDbContext : DbContext
{
    public BankGradeDbContext(DbContextOptions<BankGradeDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Agency> Agencies { get; set; }

    public virtual DbSet<ApprovalRequest> ApprovalRequests { get; set; }

    public virtual DbSet<AuditEvent> AuditEvents { get; set; }

    public virtual DbSet<Bank> Banks { get; set; }

    public virtual DbSet<Branch> Branches { get; set; }

    public virtual DbSet<CaseFile> CaseFiles { get; set; }

    public virtual DbSet<CaseTimelineEvent> CaseTimelineEvents { get; set; }

    public virtual DbSet<DisposalCertificate> DisposalCertificates { get; set; }

    public virtual DbSet<DisposalJob> DisposalJobs { get; set; }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<DocumentAccessLog> DocumentAccessLogs { get; set; }

    public virtual DbSet<DocumentCheckout> DocumentCheckouts { get; set; }

    public virtual DbSet<DocumentIndexEntry> DocumentIndexEntries { get; set; }

    public virtual DbSet<DocumentMetadatum> DocumentMetadata { get; set; }

    public virtual DbSet<DocumentPreview> DocumentPreviews { get; set; }

    public virtual DbSet<DocumentPreviewPage> DocumentPreviewPages { get; set; }

    public virtual DbSet<DocumentShareLink> DocumentShareLinks { get; set; }

    public virtual DbSet<DocumentTag> DocumentTags { get; set; }

    public virtual DbSet<DocumentVersion> DocumentVersions { get; set; }

    public virtual DbSet<ESignatureRequest> ESignatureRequests { get; set; }

    public virtual DbSet<EmailMessage> EmailMessages { get; set; }

    public virtual DbSet<ExtractionField> ExtractionFields { get; set; }

    public virtual DbSet<ExtractionResult> ExtractionResults { get; set; }

    public virtual DbSet<IndexingJob> IndexingJobs { get; set; }

    public virtual DbSet<IngestItem> IngestItems { get; set; }

    public virtual DbSet<IngestJob> IngestJobs { get; set; }

    public virtual DbSet<KycAccessLog> KycAccessLogs { get; set; }

    public virtual DbSet<KycIdentityDocument> KycIdentityDocuments { get; set; }

    public virtual DbSet<KycLock> KycLocks { get; set; }

    public virtual DbSet<KycProfile> KycProfiles { get; set; }

    public virtual DbSet<KycScreeningHit> KycScreeningHits { get; set; }

    public virtual DbSet<LegalHold> LegalHolds { get; set; }

    public virtual DbSet<LegalHoldItem> LegalHoldItems { get; set; }

    public virtual DbSet<LoanChecklistItem> LoanChecklistItems { get; set; }

    public virtual DbSet<LoanCommitteeAgendaItem> LoanCommitteeAgendaItems { get; set; }

    public virtual DbSet<LoanCommitteeDecision> LoanCommitteeDecisions { get; set; }

    public virtual DbSet<LoanCommitteeMeeting> LoanCommitteeMeetings { get; set; }

    public virtual DbSet<LoanContractPacket> LoanContractPackets { get; set; }

    public virtual DbSet<LoanFile> LoanFiles { get; set; }

    public virtual DbSet<LoanGuarantee> LoanGuarantees { get; set; }

    public virtual DbSet<LoanProductTemplate> LoanProductTemplates { get; set; }

    public virtual DbSet<LoanRequiredDocument> LoanRequiredDocuments { get; set; }

    public virtual DbSet<LoanWorkflowStep> LoanWorkflowSteps { get; set; }

    public virtual DbSet<NotificationAttempt> NotificationAttempts { get; set; }

    public virtual DbSet<NotificationDigest> NotificationDigests { get; set; }

    public virtual DbSet<NotificationMessage> NotificationMessages { get; set; }

    public virtual DbSet<NotificationPreference> NotificationPreferences { get; set; }

    public virtual DbSet<NotificationRule> NotificationRules { get; set; }

    public virtual DbSet<NotificationTemplate> NotificationTemplates { get; set; }

    public virtual DbSet<OcrResult> OcrResults { get; set; }

    public virtual DbSet<OutboxMessage> OutboxMessages { get; set; }

    public virtual DbSet<RecordState> RecordStates { get; set; }

    public virtual DbSet<RetentionPolicy> RetentionPolicies { get; set; }

    public virtual DbSet<RetentionRule> RetentionRules { get; set; }

    public virtual DbSet<ScanQualityAssessment> ScanQualityAssessments { get; set; }

    public virtual DbSet<ScanSession> ScanSessions { get; set; }

    public virtual DbSet<UserDelegation> UserDelegations { get; set; }

    public virtual DbSet<UserProfile> UserProfiles { get; set; }

    public virtual DbSet<ZipArchive> ZipArchives { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("pgcrypto");

        modelBuilder.Entity<Agency>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("agencies_pkey");

            entity.ToTable("agencies", "ged");

            entity.HasIndex(e => e.BankId, "ix_agencies_bank");

            entity.HasIndex(e => new { e.BankId, e.Code }, "ux_agencies_bank_code").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Address).HasColumnName("address");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Bank).WithMany(p => p.Agencies)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("agencies_bank_id_fkey");
        });

        modelBuilder.Entity<ApprovalRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("approval_requests_pkey");

            entity.ToTable("approval_requests", "ged");

            entity.HasIndex(e => e.BankId, "ix_approval_requests_bank");

            entity.HasIndex(e => e.Status, "ix_approval_requests_status");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.ApprovedByUserId).HasColumnName("approved_by_user_id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DecidedAt).HasColumnName("decided_at");
            entity.Property(e => e.PayloadJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("payload_json");
            entity.Property(e => e.Reason).HasColumnName("reason");
            entity.Property(e => e.RequestedByUserId).HasColumnName("requested_by_user_id");
            entity.Property(e => e.ResourceId).HasColumnName("resource_id");
            entity.Property(e => e.ResourceType).HasColumnName("resource_type");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Type).HasColumnName("type");

            entity.HasOne(d => d.ApprovedByUser).WithMany(p => p.ApprovalRequestApprovedByUsers)
                .HasForeignKey(d => d.ApprovedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("approval_requests_approved_by_user_id_fkey");

            entity.HasOne(d => d.Bank).WithMany(p => p.ApprovalRequests)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("approval_requests_bank_id_fkey");

            entity.HasOne(d => d.RequestedByUser).WithMany(p => p.ApprovalRequestRequestedByUsers)
                .HasForeignKey(d => d.RequestedByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("approval_requests_requested_by_user_id_fkey");
        });

        modelBuilder.Entity<AuditEvent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("audit_events_pkey");

            entity.ToTable("audit_events", "ged");

            entity.HasIndex(e => e.BankId, "ix_audit_events_bank");

            entity.HasIndex(e => new { e.EntityType, e.EntityId }, "ix_audit_events_entity");

            entity.HasIndex(e => e.OccurredAt, "ix_audit_events_occurred");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Action).HasColumnName("action");
            entity.Property(e => e.ActorKeycloakId).HasColumnName("actor_keycloak_id");
            entity.Property(e => e.ActorUserId).HasColumnName("actor_user_id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.CorrelationId).HasColumnName("correlation_id");
            entity.Property(e => e.DetailsJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("details_json");
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.EntityType).HasColumnName("entity_type");
            entity.Property(e => e.Ip).HasColumnName("ip");
            entity.Property(e => e.OccurredAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("occurred_at");
            entity.Property(e => e.UserAgent).HasColumnName("user_agent");

            entity.HasOne(d => d.ActorUser).WithMany(p => p.AuditEvents)
                .HasForeignKey(d => d.ActorUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("audit_events_actor_user_id_fkey");

            entity.HasOne(d => d.Bank).WithMany(p => p.AuditEvents)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("audit_events_bank_id_fkey");
        });

        modelBuilder.Entity<Bank>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("banks_pkey");

            entity.ToTable("banks", "ged");

            entity.HasIndex(e => e.Code, "ux_banks_code").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<Branch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("branches_pkey");

            entity.ToTable("branches", "ged");

            entity.HasIndex(e => e.AgencyId, "ix_branches_agency");

            entity.HasIndex(e => new { e.AgencyId, e.Code }, "ux_branches_agency_code").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Address).HasColumnName("address");
            entity.Property(e => e.AgencyId).HasColumnName("agency_id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Agency).WithMany(p => p.Branches)
                .HasForeignKey(d => d.AgencyId)
                .HasConstraintName("branches_agency_id_fkey");
        });

        modelBuilder.Entity<CaseFile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("case_files_pkey");

            entity.ToTable("case_files", "ged");

            entity.HasIndex(e => e.BankId, "ix_case_files_bank");

            entity.HasIndex(e => e.CustomerCif, "ix_case_files_customer_cif");

            entity.HasIndex(e => e.CustomerCin, "ix_case_files_customer_cin");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AgencyId).HasColumnName("agency_id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.BranchId).HasColumnName("branch_id");
            entity.Property(e => e.CaseType).HasColumnName("case_type");
            entity.Property(e => e.ClosedAt).HasColumnName("closed_at");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CustomerCif).HasColumnName("customer_cif");
            entity.Property(e => e.CustomerCin).HasColumnName("customer_cin");
            entity.Property(e => e.OwnerUserId).HasColumnName("owner_user_id");
            entity.Property(e => e.Reference).HasColumnName("reference");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Title).HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Agency).WithMany(p => p.CaseFiles)
                .HasForeignKey(d => d.AgencyId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("case_files_agency_id_fkey");

            entity.HasOne(d => d.Bank).WithMany(p => p.CaseFiles)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("case_files_bank_id_fkey");

            entity.HasOne(d => d.Branch).WithMany(p => p.CaseFiles)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("case_files_branch_id_fkey");

            entity.HasOne(d => d.OwnerUser).WithMany(p => p.CaseFiles)
                .HasForeignKey(d => d.OwnerUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("case_files_owner_user_id_fkey");
        });

        modelBuilder.Entity<CaseTimelineEvent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("case_timeline_events_pkey");

            entity.ToTable("case_timeline_events", "ged");

            entity.HasIndex(e => e.CaseFileId, "ix_case_timeline_case");

            entity.HasIndex(e => e.CreatedAt, "ix_case_timeline_created");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CaseFileId).HasColumnName("case_file_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.DataJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("data_json");
            entity.Property(e => e.EventType).HasColumnName("event_type");
            entity.Property(e => e.Message).HasColumnName("message");

            entity.HasOne(d => d.CaseFile).WithMany(p => p.CaseTimelineEvents)
                .HasForeignKey(d => d.CaseFileId)
                .HasConstraintName("case_timeline_events_case_file_id_fkey");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.CaseTimelineEvents)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("case_timeline_events_created_by_user_id_fkey");
        });

        modelBuilder.Entity<DisposalCertificate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("disposal_certificates_pkey");

            entity.ToTable("disposal_certificates", "ged");

            entity.HasIndex(e => e.CertificateNo, "ux_disposal_certificates_no").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CertificateNo).HasColumnName("certificate_no");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DisposalJobId).HasColumnName("disposal_job_id");
            entity.Property(e => e.PdfDocumentId).HasColumnName("pdf_document_id");
            entity.Property(e => e.Sha256).HasColumnName("sha256");

            entity.HasOne(d => d.DisposalJob).WithMany(p => p.DisposalCertificates)
                .HasForeignKey(d => d.DisposalJobId)
                .HasConstraintName("disposal_certificates_disposal_job_id_fkey");

            entity.HasOne(d => d.PdfDocument).WithMany(p => p.DisposalCertificates)
                .HasForeignKey(d => d.PdfDocumentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("disposal_certificates_pdf_document_id_fkey");
        });

        modelBuilder.Entity<DisposalJob>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("disposal_jobs_pkey");

            entity.ToTable("disposal_jobs", "ged");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.CompletedAt).HasColumnName("completed_at");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.RunAt).HasColumnName("run_at");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.SummaryJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("summary_json");

            entity.HasOne(d => d.Bank).WithMany(p => p.DisposalJobs)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("disposal_jobs_bank_id_fkey");
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("documents_pkey");

            entity.ToTable("documents", "ged");

            entity.HasIndex(e => e.BankId, "ix_documents_bank");

            entity.HasIndex(e => e.CaseFileId, "ix_documents_case");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.CaseFileId).HasColumnName("case_file_id");
            entity.Property(e => e.ConfidentialityLevel).HasColumnName("confidentiality_level");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CurrentVersionId).HasColumnName("current_version_id");
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");
            entity.Property(e => e.DocumentType).HasColumnName("document_type");
            entity.Property(e => e.OwnerUserId).HasColumnName("owner_user_id");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Title).HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Bank).WithMany(p => p.Documents)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("documents_bank_id_fkey");

            entity.HasOne(d => d.CaseFile).WithMany(p => p.Documents)
                .HasForeignKey(d => d.CaseFileId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("documents_case_file_id_fkey");

            entity.HasOne(d => d.CurrentVersion).WithMany(p => p.Documents)
                .HasForeignKey(d => d.CurrentVersionId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_documents_current_version");

            entity.HasOne(d => d.OwnerUser).WithMany(p => p.Documents)
                .HasForeignKey(d => d.OwnerUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("documents_owner_user_id_fkey");

            entity.HasMany(d => d.Tags).WithMany(p => p.Documents)
                .UsingEntity<Dictionary<string, object>>(
                    "DocumentTagLink",
                    r => r.HasOne<DocumentTag>().WithMany()
                        .HasForeignKey("TagId")
                        .HasConstraintName("document_tag_links_tag_id_fkey"),
                    l => l.HasOne<Document>().WithMany()
                        .HasForeignKey("DocumentId")
                        .HasConstraintName("document_tag_links_document_id_fkey"),
                    j =>
                    {
                        j.HasKey("DocumentId", "TagId").HasName("document_tag_links_pkey");
                        j.ToTable("document_tag_links", "ged");
                        j.IndexerProperty<Guid>("DocumentId").HasColumnName("document_id");
                        j.IndexerProperty<Guid>("TagId").HasColumnName("tag_id");
                    });
        });

        modelBuilder.Entity<DocumentAccessLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("document_access_logs_pkey");

            entity.ToTable("document_access_logs", "ged");

            entity.HasIndex(e => e.BankId, "ix_doc_access_bank");

            entity.HasIndex(e => e.DocumentId, "ix_doc_access_doc");

            entity.HasIndex(e => e.OccurredAt, "ix_doc_access_time");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Action).HasColumnName("action");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.DetailsJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("details_json");
            entity.Property(e => e.DocumentId).HasColumnName("document_id");
            entity.Property(e => e.Ip).HasColumnName("ip");
            entity.Property(e => e.OccurredAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("occurred_at");
            entity.Property(e => e.UserAgent).HasColumnName("user_agent");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.VersionId).HasColumnName("version_id");

            entity.HasOne(d => d.Bank).WithMany(p => p.DocumentAccessLogs)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("document_access_logs_bank_id_fkey");

            entity.HasOne(d => d.Document).WithMany(p => p.DocumentAccessLogs)
                .HasForeignKey(d => d.DocumentId)
                .HasConstraintName("document_access_logs_document_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.DocumentAccessLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("document_access_logs_user_id_fkey");

            entity.HasOne(d => d.Version).WithMany(p => p.DocumentAccessLogs)
                .HasForeignKey(d => d.VersionId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("document_access_logs_version_id_fkey");
        });

        modelBuilder.Entity<DocumentCheckout>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("document_checkouts_pkey");

            entity.ToTable("document_checkouts", "ged");

            entity.HasIndex(e => e.DocumentId, "document_checkouts_document_id_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CheckedOutAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("checked_out_at");
            entity.Property(e => e.CheckedOutByUserId).HasColumnName("checked_out_by_user_id");
            entity.Property(e => e.DocumentId).HasColumnName("document_id");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");

            entity.HasOne(d => d.CheckedOutByUser).WithMany(p => p.DocumentCheckouts)
                .HasForeignKey(d => d.CheckedOutByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("document_checkouts_checked_out_by_user_id_fkey");

            entity.HasOne(d => d.Document).WithOne(p => p.DocumentCheckout)
                .HasForeignKey<DocumentCheckout>(d => d.DocumentId)
                .HasConstraintName("document_checkouts_document_id_fkey");
        });

        modelBuilder.Entity<DocumentIndexEntry>(entity =>
        {
            entity.HasKey(e => e.DocumentId).HasName("document_index_entries_pkey");

            entity.ToTable("document_index_entries", "ged");

            entity.Property(e => e.DocumentId)
                .ValueGeneratedNever()
                .HasColumnName("document_id");
            entity.Property(e => e.ContentHash).HasColumnName("content_hash");
            entity.Property(e => e.IndexStatus).HasColumnName("index_status");
            entity.Property(e => e.IndexedAt).HasColumnName("indexed_at");
            entity.Property(e => e.OpensearchId).HasColumnName("opensearch_id");
            entity.Property(e => e.VersionId).HasColumnName("version_id");

            entity.HasOne(d => d.Document).WithOne(p => p.DocumentIndexEntry)
                .HasForeignKey<DocumentIndexEntry>(d => d.DocumentId)
                .HasConstraintName("document_index_entries_document_id_fkey");

            entity.HasOne(d => d.Version).WithMany(p => p.DocumentIndexEntries)
                .HasForeignKey(d => d.VersionId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("document_index_entries_version_id_fkey");
        });

        modelBuilder.Entity<DocumentMetadatum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("document_metadata_pkey");

            entity.ToTable("document_metadata", "ged");

            entity.HasIndex(e => new { e.DocumentId, e.Key }, "ux_document_metadata_doc_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DocumentId).HasColumnName("document_id");
            entity.Property(e => e.Key).HasColumnName("key");
            entity.Property(e => e.ValueDate).HasColumnName("value_date");
            entity.Property(e => e.ValueJson)
                .HasColumnType("jsonb")
                .HasColumnName("value_json");
            entity.Property(e => e.ValueNumber)
                .HasPrecision(24, 6)
                .HasColumnName("value_number");
            entity.Property(e => e.ValueText).HasColumnName("value_text");

            entity.HasOne(d => d.Document).WithMany(p => p.DocumentMetadata)
                .HasForeignKey(d => d.DocumentId)
                .HasConstraintName("document_metadata_document_id_fkey");
        });

        modelBuilder.Entity<DocumentPreview>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("document_previews_pkey");

            entity.ToTable("document_previews", "ged");

            entity.HasIndex(e => e.DocumentVersionId, "document_previews_document_version_id_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DocumentVersionId).HasColumnName("document_version_id");
            entity.Property(e => e.Pages).HasColumnName("pages");
            entity.Property(e => e.PreviewStatus).HasColumnName("preview_status");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.DocumentVersion).WithOne(p => p.DocumentPreview)
                .HasForeignKey<DocumentPreview>(d => d.DocumentVersionId)
                .HasConstraintName("document_previews_document_version_id_fkey");
        });

        modelBuilder.Entity<DocumentPreviewPage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("document_preview_pages_pkey");

            entity.ToTable("document_preview_pages", "ged");

            entity.HasIndex(e => new { e.DocumentPreviewId, e.PageNumber }, "document_preview_pages_document_preview_id_page_number_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DocumentPreviewId).HasColumnName("document_preview_id");
            entity.Property(e => e.Height).HasColumnName("height");
            entity.Property(e => e.PageNumber).HasColumnName("page_number");
            entity.Property(e => e.StorageKey).HasColumnName("storage_key");
            entity.Property(e => e.Width).HasColumnName("width");

            entity.HasOne(d => d.DocumentPreview).WithMany(p => p.DocumentPreviewPages)
                .HasForeignKey(d => d.DocumentPreviewId)
                .HasConstraintName("document_preview_pages_document_preview_id_fkey");
        });

        modelBuilder.Entity<DocumentShareLink>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("document_share_links_pkey");

            entity.ToTable("document_share_links", "ged");

            entity.HasIndex(e => e.DocumentId, "ix_document_share_links_doc");

            entity.HasIndex(e => e.Token, "ux_document_share_links_token").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.DocumentId).HasColumnName("document_id");
            entity.Property(e => e.Downloads).HasColumnName("downloads");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");
            entity.Property(e => e.MaxDownloads).HasColumnName("max_downloads");
            entity.Property(e => e.RevokedAt).HasColumnName("revoked_at");
            entity.Property(e => e.Token).HasColumnName("token");
            entity.Property(e => e.WatermarkText).HasColumnName("watermark_text");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.DocumentShareLinks)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("document_share_links_created_by_user_id_fkey");

            entity.HasOne(d => d.Document).WithMany(p => p.DocumentShareLinks)
                .HasForeignKey(d => d.DocumentId)
                .HasConstraintName("document_share_links_document_id_fkey");
        });

        modelBuilder.Entity<DocumentTag>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("document_tags_pkey");

            entity.ToTable("document_tags", "ged");

            entity.HasIndex(e => new { e.BankId, e.Name }, "ux_document_tags_bank_name").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.Color).HasColumnName("color");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Name).HasColumnName("name");

            entity.HasOne(d => d.Bank).WithMany(p => p.DocumentTags)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("document_tags_bank_id_fkey");
        });

        modelBuilder.Entity<DocumentVersion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("document_versions_pkey");

            entity.ToTable("document_versions", "ged");

            entity.HasIndex(e => e.DocumentId, "ix_document_versions_doc");

            entity.HasIndex(e => new { e.DocumentId, e.VersionNumber }, "ux_document_versions_doc_ver").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.DocumentId).HasColumnName("document_id");
            entity.Property(e => e.ExtractionStatus).HasColumnName("extraction_status");
            entity.Property(e => e.FileName).HasColumnName("file_name");
            entity.Property(e => e.FileSize).HasColumnName("file_size");
            entity.Property(e => e.IsTextPdf).HasColumnName("is_text_pdf");
            entity.Property(e => e.MetadataJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("metadata_json");
            entity.Property(e => e.MimeType).HasColumnName("mime_type");
            entity.Property(e => e.OcrStatus).HasColumnName("ocr_status");
            entity.Property(e => e.Sha256).HasColumnName("sha256");
            entity.Property(e => e.StorageKey).HasColumnName("storage_key");
            entity.Property(e => e.StorageProvider).HasColumnName("storage_provider");
            entity.Property(e => e.VersionNumber).HasColumnName("version_number");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.DocumentVersions)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("document_versions_created_by_user_id_fkey");

            entity.HasOne(d => d.Document).WithMany(p => p.DocumentVersions)
                .HasForeignKey(d => d.DocumentId)
                .HasConstraintName("document_versions_document_id_fkey");
        });

        modelBuilder.Entity<ESignatureRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("e_signature_requests_pkey");

            entity.ToTable("e_signature_requests", "ged");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CompletedAt).HasColumnName("completed_at");
            entity.Property(e => e.ExternalId).HasColumnName("external_id");
            entity.Property(e => e.LoanFileId).HasColumnName("loan_file_id");
            entity.Property(e => e.PayloadJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("payload_json");
            entity.Property(e => e.Provider).HasColumnName("provider");
            entity.Property(e => e.RequestedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("requested_at");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.HasOne(d => d.LoanFile).WithMany(p => p.ESignatureRequests)
                .HasForeignKey(d => d.LoanFileId)
                .HasConstraintName("e_signature_requests_loan_file_id_fkey");
        });

        modelBuilder.Entity<EmailMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("email_messages_pkey");

            entity.ToTable("email_messages", "ged");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.FromAddress).HasColumnName("from_address");
            entity.Property(e => e.IngestJobId).HasColumnName("ingest_job_id");
            entity.Property(e => e.MessageId).HasColumnName("message_id");
            entity.Property(e => e.RawStorageKey).HasColumnName("raw_storage_key");
            entity.Property(e => e.ReceivedAt).HasColumnName("received_at");
            entity.Property(e => e.Subject).HasColumnName("subject");
            entity.Property(e => e.ToAddresses).HasColumnName("to_addresses");

            entity.HasOne(d => d.IngestJob).WithMany(p => p.EmailMessages)
                .HasForeignKey(d => d.IngestJobId)
                .HasConstraintName("email_messages_ingest_job_id_fkey");
        });

        modelBuilder.Entity<ExtractionField>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("extraction_fields_pkey");

            entity.ToTable("extraction_fields", "ged");

            entity.HasIndex(e => e.FieldKey, "ix_extraction_fields_key");

            entity.HasIndex(e => e.ExtractionResultId, "ix_extraction_fields_result");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BboxJson)
                .HasColumnType("jsonb")
                .HasColumnName("bbox_json");
            entity.Property(e => e.Confidence)
                .HasPrecision(5, 2)
                .HasColumnName("confidence");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.ExtractionResultId).HasColumnName("extraction_result_id");
            entity.Property(e => e.FieldKey).HasColumnName("field_key");
            entity.Property(e => e.FieldLabel).HasColumnName("field_label");
            entity.Property(e => e.PageNumber).HasColumnName("page_number");
            entity.Property(e => e.ValueJson)
                .HasColumnType("jsonb")
                .HasColumnName("value_json");
            entity.Property(e => e.ValueText).HasColumnName("value_text");

            entity.HasOne(d => d.ExtractionResult).WithMany(p => p.ExtractionFields)
                .HasForeignKey(d => d.ExtractionResultId)
                .HasConstraintName("extraction_fields_extraction_result_id_fkey");
        });

        modelBuilder.Entity<ExtractionResult>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("extraction_results_pkey");

            entity.ToTable("extraction_results", "ged");

            entity.HasIndex(e => e.DocumentVersionId, "ix_extraction_results_version");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DocumentVersionId).HasColumnName("document_version_id");
            entity.Property(e => e.ExtractorVersion).HasColumnName("extractor_version");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.HasOne(d => d.DocumentVersion).WithMany(p => p.ExtractionResults)
                .HasForeignKey(d => d.DocumentVersionId)
                .HasConstraintName("extraction_results_document_version_id_fkey");
        });

        modelBuilder.Entity<IndexingJob>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("indexing_jobs_pkey");

            entity.ToTable("indexing_jobs", "ged");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Error).HasColumnName("error");
            entity.Property(e => e.FinishedAt).HasColumnName("finished_at");
            entity.Property(e => e.StartedAt).HasColumnName("started_at");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.HasOne(d => d.Bank).WithMany(p => p.IndexingJobs)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("indexing_jobs_bank_id_fkey");
        });

        modelBuilder.Entity<IngestItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ingest_items_pkey");

            entity.ToTable("ingest_items", "ged");

            entity.HasIndex(e => e.IngestJobId, "ix_ingest_items_job");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DocumentId).HasColumnName("document_id");
            entity.Property(e => e.ErrorsJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("errors_json");
            entity.Property(e => e.IngestJobId).HasColumnName("ingest_job_id");
            entity.Property(e => e.MimeType).HasColumnName("mime_type");
            entity.Property(e => e.OriginalName).HasColumnName("original_name");
            entity.Property(e => e.Size).HasColumnName("size");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.HasOne(d => d.Document).WithMany(p => p.IngestItems)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("ingest_items_document_id_fkey");

            entity.HasOne(d => d.IngestJob).WithMany(p => p.IngestItems)
                .HasForeignKey(d => d.IngestJobId)
                .HasConstraintName("ingest_items_ingest_job_id_fkey");
        });

        modelBuilder.Entity<IngestJob>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ingest_jobs_pkey");

            entity.ToTable("ingest_jobs", "ged");

            entity.HasIndex(e => e.BankId, "ix_ingest_jobs_bank");

            entity.HasIndex(e => e.Status, "ix_ingest_jobs_status");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.DataJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("data_json");
            entity.Property(e => e.FinishedAt).HasColumnName("finished_at");
            entity.Property(e => e.SourceType).HasColumnName("source_type");
            entity.Property(e => e.StartedAt).HasColumnName("started_at");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.HasOne(d => d.Bank).WithMany(p => p.IngestJobs)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("ingest_jobs_bank_id_fkey");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.IngestJobs)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("ingest_jobs_created_by_user_id_fkey");
        });

        modelBuilder.Entity<KycAccessLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("kyc_access_logs_pkey");

            entity.ToTable("kyc_access_logs", "ged");

            entity.HasIndex(e => e.KycProfileId, "ix_kyc_access_profile");

            entity.HasIndex(e => e.OccurredAt, "ix_kyc_access_time");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Ip).HasColumnName("ip");
            entity.Property(e => e.KycProfileId).HasColumnName("kyc_profile_id");
            entity.Property(e => e.OccurredAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("occurred_at");
            entity.Property(e => e.Purpose).HasColumnName("purpose");
            entity.Property(e => e.UserAgent).HasColumnName("user_agent");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.KycProfile).WithMany(p => p.KycAccessLogs)
                .HasForeignKey(d => d.KycProfileId)
                .HasConstraintName("kyc_access_logs_kyc_profile_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.KycAccessLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("kyc_access_logs_user_id_fkey");
        });

        modelBuilder.Entity<KycIdentityDocument>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("kyc_identity_documents_pkey");

            entity.ToTable("kyc_identity_documents", "ged");

            entity.HasIndex(e => e.KycProfileId, "ix_kyc_id_docs_profile");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DocType).HasColumnName("doc_type");
            entity.Property(e => e.DocumentId).HasColumnName("document_id");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.IssueDate).HasColumnName("issue_date");
            entity.Property(e => e.IssuedBy).HasColumnName("issued_by");
            entity.Property(e => e.KycProfileId).HasColumnName("kyc_profile_id");
            entity.Property(e => e.Number).HasColumnName("number");

            entity.HasOne(d => d.Document).WithMany(p => p.KycIdentityDocuments)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("kyc_identity_documents_document_id_fkey");

            entity.HasOne(d => d.KycProfile).WithMany(p => p.KycIdentityDocuments)
                .HasForeignKey(d => d.KycProfileId)
                .HasConstraintName("kyc_identity_documents_kyc_profile_id_fkey");
        });

        modelBuilder.Entity<KycLock>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("kyc_locks_pkey");

            entity.ToTable("kyc_locks", "ged");

            entity.HasIndex(e => e.KycProfileId, "kyc_locks_kyc_profile_id_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.KycProfileId).HasColumnName("kyc_profile_id");
            entity.Property(e => e.LockedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("locked_at");
            entity.Property(e => e.LockedByUserId).HasColumnName("locked_by_user_id");
            entity.Property(e => e.Reason).HasColumnName("reason");

            entity.HasOne(d => d.KycProfile).WithOne(p => p.KycLock)
                .HasForeignKey<KycLock>(d => d.KycProfileId)
                .HasConstraintName("kyc_locks_kyc_profile_id_fkey");

            entity.HasOne(d => d.LockedByUser).WithMany(p => p.KycLocks)
                .HasForeignKey(d => d.LockedByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("kyc_locks_locked_by_user_id_fkey");
        });

        modelBuilder.Entity<KycProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("kyc_profiles_pkey");

            entity.ToTable("kyc_profiles", "ged");

            entity.HasIndex(e => e.BankId, "ix_kyc_profiles_bank");

            entity.HasIndex(e => e.CustomerCin, "ix_kyc_profiles_cin");

            entity.HasIndex(e => e.CaseFileId, "kyc_profiles_case_file_id_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.CaseFileId).HasColumnName("case_file_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CustomerCif).HasColumnName("customer_cif");
            entity.Property(e => e.CustomerCin).HasColumnName("customer_cin");
            entity.Property(e => e.RiskLevel).HasColumnName("risk_level");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Bank).WithMany(p => p.KycProfiles)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("kyc_profiles_bank_id_fkey");

            entity.HasOne(d => d.CaseFile).WithOne(p => p.KycProfile)
                .HasForeignKey<KycProfile>(d => d.CaseFileId)
                .HasConstraintName("kyc_profiles_case_file_id_fkey");
        });

        modelBuilder.Entity<KycScreeningHit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("kyc_screening_hits_pkey");

            entity.ToTable("kyc_screening_hits", "ged");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DetailsJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("details_json");
            entity.Property(e => e.HitScore)
                .HasPrecision(5, 2)
                .HasColumnName("hit_score");
            entity.Property(e => e.KycProfileId).HasColumnName("kyc_profile_id");
            entity.Property(e => e.MatchedName).HasColumnName("matched_name");
            entity.Property(e => e.ResolvedAt).HasColumnName("resolved_at");
            entity.Property(e => e.ResolvedByUserId).HasColumnName("resolved_by_user_id");
            entity.Property(e => e.Source).HasColumnName("source");

            entity.HasOne(d => d.KycProfile).WithMany(p => p.KycScreeningHits)
                .HasForeignKey(d => d.KycProfileId)
                .HasConstraintName("kyc_screening_hits_kyc_profile_id_fkey");

            entity.HasOne(d => d.ResolvedByUser).WithMany(p => p.KycScreeningHits)
                .HasForeignKey(d => d.ResolvedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("kyc_screening_hits_resolved_by_user_id_fkey");
        });

        modelBuilder.Entity<LegalHold>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("legal_holds_pkey");

            entity.ToTable("legal_holds", "ged");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.Reason).HasColumnName("reason");
            entity.Property(e => e.ReleasedAt).HasColumnName("released_at");

            entity.HasOne(d => d.Bank).WithMany(p => p.LegalHolds)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("legal_holds_bank_id_fkey");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.LegalHolds)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("legal_holds_created_by_user_id_fkey");
        });

        modelBuilder.Entity<LegalHoldItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("legal_hold_items_pkey");

            entity.ToTable("legal_hold_items", "ged");

            entity.HasIndex(e => e.LegalHoldId, "ix_legal_hold_items_hold");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.EntityType).HasColumnName("entity_type");
            entity.Property(e => e.LegalHoldId).HasColumnName("legal_hold_id");

            entity.HasOne(d => d.LegalHold).WithMany(p => p.LegalHoldItems)
                .HasForeignKey(d => d.LegalHoldId)
                .HasConstraintName("legal_hold_items_legal_hold_id_fkey");
        });

        modelBuilder.Entity<LoanChecklistItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("loan_checklist_items_pkey");

            entity.ToTable("loan_checklist_items", "ged");

            entity.HasIndex(e => e.LoanFileId, "ix_loan_checklist_loan");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.LoanFileId).HasColumnName("loan_file_id");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.RequirementId).HasColumnName("requirement_id");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.LoanFile).WithMany(p => p.LoanChecklistItems)
                .HasForeignKey(d => d.LoanFileId)
                .HasConstraintName("loan_checklist_items_loan_file_id_fkey");

            entity.HasOne(d => d.Requirement).WithMany(p => p.LoanChecklistItems)
                .HasForeignKey(d => d.RequirementId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("loan_checklist_items_requirement_id_fkey");
        });

        modelBuilder.Entity<LoanCommitteeAgendaItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("loan_committee_agenda_items_pkey");

            entity.ToTable("loan_committee_agenda_items", "ged");

            entity.HasIndex(e => new { e.MeetingId, e.LoanFileId }, "ux_committee_agenda_meeting_loan").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.LoanFileId).HasColumnName("loan_file_id");
            entity.Property(e => e.MeetingId).HasColumnName("meeting_id");
            entity.Property(e => e.SortOrder).HasColumnName("sort_order");

            entity.HasOne(d => d.LoanFile).WithMany(p => p.LoanCommitteeAgendaItems)
                .HasForeignKey(d => d.LoanFileId)
                .HasConstraintName("loan_committee_agenda_items_loan_file_id_fkey");

            entity.HasOne(d => d.Meeting).WithMany(p => p.LoanCommitteeAgendaItems)
                .HasForeignKey(d => d.MeetingId)
                .HasConstraintName("loan_committee_agenda_items_meeting_id_fkey");
        });

        modelBuilder.Entity<LoanCommitteeDecision>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("loan_committee_decisions_pkey");

            entity.ToTable("loan_committee_decisions", "ged");

            entity.HasIndex(e => new { e.MeetingId, e.LoanFileId }, "ux_committee_decision_meeting_loan").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.DecidedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("decided_at");
            entity.Property(e => e.DecidedByUserId).HasColumnName("decided_by_user_id");
            entity.Property(e => e.Decision).HasColumnName("decision");
            entity.Property(e => e.LoanFileId).HasColumnName("loan_file_id");
            entity.Property(e => e.MeetingId).HasColumnName("meeting_id");
            entity.Property(e => e.MinutesDocumentId).HasColumnName("minutes_document_id");
            entity.Property(e => e.Reasons).HasColumnName("reasons");

            entity.HasOne(d => d.DecidedByUser).WithMany(p => p.LoanCommitteeDecisions)
                .HasForeignKey(d => d.DecidedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("loan_committee_decisions_decided_by_user_id_fkey");

            entity.HasOne(d => d.LoanFile).WithMany(p => p.LoanCommitteeDecisions)
                .HasForeignKey(d => d.LoanFileId)
                .HasConstraintName("loan_committee_decisions_loan_file_id_fkey");

            entity.HasOne(d => d.Meeting).WithMany(p => p.LoanCommitteeDecisions)
                .HasForeignKey(d => d.MeetingId)
                .HasConstraintName("loan_committee_decisions_meeting_id_fkey");

            entity.HasOne(d => d.MinutesDocument).WithMany(p => p.LoanCommitteeDecisions)
                .HasForeignKey(d => d.MinutesDocumentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("loan_committee_decisions_minutes_document_id_fkey");
        });

        modelBuilder.Entity<LoanCommitteeMeeting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("loan_committee_meetings_pkey");

            entity.ToTable("loan_committee_meetings", "ged");

            entity.HasIndex(e => e.BankId, "ix_committee_meetings_bank");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.MeetingDate).HasColumnName("meeting_date");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Title).HasColumnName("title");

            entity.HasOne(d => d.Bank).WithMany(p => p.LoanCommitteeMeetings)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("loan_committee_meetings_bank_id_fkey");
        });

        modelBuilder.Entity<LoanContractPacket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("loan_contract_packets_pkey");

            entity.ToTable("loan_contract_packets", "ged");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.DocumentId).HasColumnName("document_id");
            entity.Property(e => e.GeneratedAt).HasColumnName("generated_at");
            entity.Property(e => e.LoanFileId).HasColumnName("loan_file_id");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.HasOne(d => d.Document).WithMany(p => p.LoanContractPackets)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("loan_contract_packets_document_id_fkey");

            entity.HasOne(d => d.LoanFile).WithMany(p => p.LoanContractPackets)
                .HasForeignKey(d => d.LoanFileId)
                .HasConstraintName("loan_contract_packets_loan_file_id_fkey");
        });

        modelBuilder.Entity<LoanFile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("loan_files_pkey");

            entity.ToTable("loan_files", "ged");

            entity.HasIndex(e => e.BankId, "ix_loan_files_bank");

            entity.HasIndex(e => e.Status, "ix_loan_files_status");

            entity.HasIndex(e => e.CaseFileId, "loan_files_case_file_id_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasPrecision(18, 3)
                .HasColumnName("amount");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.CaseFileId).HasColumnName("case_file_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasDefaultValueSql("'TND'::text")
                .HasColumnName("currency");
            entity.Property(e => e.CustomerCif).HasColumnName("customer_cif");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.SubmittedAt).HasColumnName("submitted_at");
            entity.Property(e => e.TemplateId).HasColumnName("template_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Bank).WithMany(p => p.LoanFiles)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("loan_files_bank_id_fkey");

            entity.HasOne(d => d.CaseFile).WithOne(p => p.LoanFile)
                .HasForeignKey<LoanFile>(d => d.CaseFileId)
                .HasConstraintName("loan_files_case_file_id_fkey");

            entity.HasOne(d => d.Template).WithMany(p => p.LoanFiles)
                .HasForeignKey(d => d.TemplateId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("loan_files_template_id_fkey");
        });

        modelBuilder.Entity<LoanGuarantee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("loan_guarantees_pkey");

            entity.ToTable("loan_guarantees", "ged");

            entity.HasIndex(e => e.LoanFileId, "ix_loan_guarantees_loan");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.DetailsJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("details_json");
            entity.Property(e => e.DueDate).HasColumnName("due_date");
            entity.Property(e => e.LoanFileId).HasColumnName("loan_file_id");
            entity.Property(e => e.ReleasedAt).HasColumnName("released_at");
            entity.Property(e => e.Type).HasColumnName("type");

            entity.HasOne(d => d.LoanFile).WithMany(p => p.LoanGuarantees)
                .HasForeignKey(d => d.LoanFileId)
                .HasConstraintName("loan_guarantees_loan_file_id_fkey");
        });

        modelBuilder.Entity<LoanProductTemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("loan_product_templates_pkey");

            entity.ToTable("loan_product_templates", "ged");

            entity.HasIndex(e => new { e.BankId, e.Code }, "ux_loan_templates_bank_code").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.SlaDays).HasColumnName("sla_days");

            entity.HasOne(d => d.Bank).WithMany(p => p.LoanProductTemplates)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("loan_product_templates_bank_id_fkey");
        });

        modelBuilder.Entity<LoanRequiredDocument>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("loan_required_documents_pkey");

            entity.ToTable("loan_required_documents", "ged");

            entity.HasIndex(e => e.TemplateId, "ix_loan_required_docs_template");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.DocumentType).HasColumnName("document_type");
            entity.Property(e => e.IsMandatory)
                .HasDefaultValue(true)
                .HasColumnName("is_mandatory");
            entity.Property(e => e.RulesJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("rules_json");
            entity.Property(e => e.SortOrder).HasColumnName("sort_order");
            entity.Property(e => e.TemplateId).HasColumnName("template_id");

            entity.HasOne(d => d.Template).WithMany(p => p.LoanRequiredDocuments)
                .HasForeignKey(d => d.TemplateId)
                .HasConstraintName("loan_required_documents_template_id_fkey");
        });

        modelBuilder.Entity<LoanWorkflowStep>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("loan_workflow_steps_pkey");

            entity.ToTable("loan_workflow_steps", "ged");

            entity.HasIndex(e => e.StepKey, "ix_loan_steps_key");

            entity.HasIndex(e => e.LoanFileId, "ix_loan_steps_loan");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AssignedToUserId).HasColumnName("assigned_to_user_id");
            entity.Property(e => e.DataJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("data_json");
            entity.Property(e => e.FinishedAt).HasColumnName("finished_at");
            entity.Property(e => e.LoanFileId).HasColumnName("loan_file_id");
            entity.Property(e => e.StartedAt).HasColumnName("started_at");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.StepKey).HasColumnName("step_key");

            entity.HasOne(d => d.AssignedToUser).WithMany(p => p.LoanWorkflowSteps)
                .HasForeignKey(d => d.AssignedToUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("loan_workflow_steps_assigned_to_user_id_fkey");

            entity.HasOne(d => d.LoanFile).WithMany(p => p.LoanWorkflowSteps)
                .HasForeignKey(d => d.LoanFileId)
                .HasConstraintName("loan_workflow_steps_loan_file_id_fkey");
        });

        modelBuilder.Entity<NotificationAttempt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("notification_attempts_pkey");

            entity.ToTable("notification_attempts", "ged");

            entity.HasIndex(e => e.MessageId, "ix_notif_attempts_message");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AttemptNo)
                .HasDefaultValue(1)
                .HasColumnName("attempt_no");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Error).HasColumnName("error");
            entity.Property(e => e.MessageId).HasColumnName("message_id");
            entity.Property(e => e.ProviderResponse).HasColumnName("provider_response");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.HasOne(d => d.Message).WithMany(p => p.NotificationAttempts)
                .HasForeignKey(d => d.MessageId)
                .HasConstraintName("notification_attempts_message_id_fkey");
        });

        modelBuilder.Entity<NotificationDigest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("notification_digests_pkey");

            entity.ToTable("notification_digests", "ged");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Locale)
                .HasDefaultValueSql("'fr'::text")
                .HasColumnName("locale");
            entity.Property(e => e.Period).HasColumnName("period");
            entity.Property(e => e.SentAt).HasColumnName("sent_at");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.WindowEnd).HasColumnName("window_end");
            entity.Property(e => e.WindowStart).HasColumnName("window_start");

            entity.HasOne(d => d.Bank).WithMany(p => p.NotificationDigests)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("notification_digests_bank_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.NotificationDigests)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("notification_digests_user_id_fkey");
        });

        modelBuilder.Entity<NotificationMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("notification_messages_pkey");

            entity.ToTable("notification_messages", "ged");

            entity.HasIndex(e => e.BankId, "ix_notif_messages_bank");

            entity.HasIndex(e => e.Status, "ix_notif_messages_status");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.Body).HasColumnName("body");
            entity.Property(e => e.Channel).HasColumnName("channel");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DataJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("data_json");
            entity.Property(e => e.ScheduledAt).HasColumnName("scheduled_at");
            entity.Property(e => e.SentAt).HasColumnName("sent_at");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Subject).HasColumnName("subject");
            entity.Property(e => e.TemplateKey).HasColumnName("template_key");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Bank).WithMany(p => p.NotificationMessages)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("notification_messages_bank_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.NotificationMessages)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("notification_messages_user_id_fkey");
        });

        modelBuilder.Entity<NotificationPreference>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("notification_preferences_pkey");

            entity.ToTable("notification_preferences", "ged");

            entity.HasIndex(e => new { e.UserId, e.Channel }, "notification_preferences_user_id_channel_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Channel).HasColumnName("channel");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.IsEnabled)
                .HasDefaultValue(true)
                .HasColumnName("is_enabled");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.NotificationPreferences)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("notification_preferences_user_id_fkey");
        });

        modelBuilder.Entity<NotificationRule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("notification_rules_pkey");

            entity.ToTable("notification_rules", "ged");

            entity.HasIndex(e => new { e.BankId, e.Key }, "ux_notif_rules_bank_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Key).HasColumnName("key");
            entity.Property(e => e.RuleJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("rule_json");

            entity.HasOne(d => d.Bank).WithMany(p => p.NotificationRules)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("notification_rules_bank_id_fkey");
        });

        modelBuilder.Entity<NotificationTemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("notification_templates_pkey");

            entity.ToTable("notification_templates", "ged");

            entity.HasIndex(e => new { e.BankId, e.Key, e.Channel, e.Locale }, "ux_notif_templates_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.Body).HasColumnName("body");
            entity.Property(e => e.Channel).HasColumnName("channel");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Key).HasColumnName("key");
            entity.Property(e => e.Locale)
                .HasDefaultValueSql("'fr'::text")
                .HasColumnName("locale");
            entity.Property(e => e.Subject).HasColumnName("subject");

            entity.HasOne(d => d.Bank).WithMany(p => p.NotificationTemplates)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("notification_templates_bank_id_fkey");
        });

        modelBuilder.Entity<OcrResult>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ocr_results_pkey");

            entity.ToTable("ocr_results", "ged");

            entity.HasIndex(e => e.DocumentVersionId, "ocr_results_document_version_id_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Confidence)
                .HasPrecision(5, 2)
                .HasColumnName("confidence");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DocumentVersionId).HasColumnName("document_version_id");
            entity.Property(e => e.Engine).HasColumnName("engine");
            entity.Property(e => e.Language).HasColumnName("language");
            entity.Property(e => e.TextContent).HasColumnName("text_content");

            entity.HasOne(d => d.DocumentVersion).WithOne(p => p.OcrResult)
                .HasForeignKey<OcrResult>(d => d.DocumentVersionId)
                .HasConstraintName("ocr_results_document_version_id_fkey");
        });

        modelBuilder.Entity<OutboxMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("outbox_messages_pkey");

            entity.ToTable("outbox_messages", "ged");

            entity.HasIndex(e => e.ProcessedAt, "ix_outbox_processed_at");

            entity.HasIndex(e => new { e.Status, e.AvailableAt }, "ix_outbox_status_available");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AggregateId).HasColumnName("aggregate_id");
            entity.Property(e => e.AggregateType).HasColumnName("aggregate_type");
            entity.Property(e => e.AvailableAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("available_at");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.Error).HasColumnName("error");
            entity.Property(e => e.HeadersJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("headers_json");
            entity.Property(e => e.MessageType).HasColumnName("message_type");
            entity.Property(e => e.OccurredAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("occurred_at");
            entity.Property(e => e.PayloadJson)
                .HasColumnType("jsonb")
                .HasColumnName("payload_json");
            entity.Property(e => e.ProcessedAt).HasColumnName("processed_at");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.HasOne(d => d.Bank).WithMany(p => p.OutboxMessages)
                .HasForeignKey(d => d.BankId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("outbox_messages_bank_id_fkey");
        });

        modelBuilder.Entity<RecordState>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("record_states_pkey");

            entity.ToTable("record_states", "ged");

            entity.HasIndex(e => e.BankId, "ix_record_states_bank");

            entity.HasIndex(e => e.State, "ix_record_states_state");

            entity.HasIndex(e => new { e.EntityType, e.EntityId }, "record_states_entity_type_entity_id_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.EntityType).HasColumnName("entity_type");
            entity.Property(e => e.NextActionAt).HasColumnName("next_action_at");
            entity.Property(e => e.PolicyId).HasColumnName("policy_id");
            entity.Property(e => e.State).HasColumnName("state");
            entity.Property(e => e.StateChangedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("state_changed_at");

            entity.HasOne(d => d.Bank).WithMany(p => p.RecordStates)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("record_states_bank_id_fkey");

            entity.HasOne(d => d.Policy).WithMany(p => p.RecordStates)
                .HasForeignKey(d => d.PolicyId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("record_states_policy_id_fkey");
        });

        modelBuilder.Entity<RetentionPolicy>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("retention_policies_pkey");

            entity.ToTable("retention_policies", "ged");

            entity.HasIndex(e => new { e.BankId, e.Code }, "ux_retention_policies_bank_code").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name).HasColumnName("name");

            entity.HasOne(d => d.Bank).WithMany(p => p.RetentionPolicies)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("retention_policies_bank_id_fkey");
        });

        modelBuilder.Entity<RetentionRule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("retention_rules_pkey");

            entity.ToTable("retention_rules", "ged");

            entity.HasIndex(e => e.PolicyId, "ix_retention_rules_policy");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AppliesToEntity).HasColumnName("applies_to_entity");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.EventTrigger).HasColumnName("event_trigger");
            entity.Property(e => e.FilterJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("filter_json");
            entity.Property(e => e.PolicyId).HasColumnName("policy_id");
            entity.Property(e => e.RetentionDays).HasColumnName("retention_days");

            entity.HasOne(d => d.Policy).WithMany(p => p.RetentionRules)
                .HasForeignKey(d => d.PolicyId)
                .HasConstraintName("retention_rules_policy_id_fkey");
        });

        modelBuilder.Entity<ScanQualityAssessment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("scan_quality_assessments_pkey");

            entity.ToTable("scan_quality_assessments", "ged");

            entity.HasIndex(e => e.DocumentVersionId, "scan_quality_assessments_document_version_id_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AngleDegrees)
                .HasPrecision(6, 2)
                .HasColumnName("angle_degrees");
            entity.Property(e => e.BlurScore)
                .HasPrecision(5, 2)
                .HasColumnName("blur_score");
            entity.Property(e => e.ContrastScore)
                .HasPrecision(5, 2)
                .HasColumnName("contrast_score");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DetailsJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("details_json");
            entity.Property(e => e.DocumentVersionId).HasColumnName("document_version_id");
            entity.Property(e => e.OverallScore)
                .HasPrecision(5, 2)
                .HasColumnName("overall_score");
            entity.Property(e => e.Passed)
                .HasDefaultValue(true)
                .HasColumnName("passed");

            entity.HasOne(d => d.DocumentVersion).WithOne(p => p.ScanQualityAssessment)
                .HasForeignKey<ScanQualityAssessment>(d => d.DocumentVersionId)
                .HasConstraintName("scan_quality_assessments_document_version_id_fkey");
        });

        modelBuilder.Entity<ScanSession>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("scan_sessions_pkey");

            entity.ToTable("scan_sessions", "ged");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DeviceId).HasColumnName("device_id");
            entity.Property(e => e.DeviceType).HasColumnName("device_type");
            entity.Property(e => e.IngestJobId).HasColumnName("ingest_job_id");
            entity.Property(e => e.OperatorUserId).HasColumnName("operator_user_id");

            entity.HasOne(d => d.IngestJob).WithMany(p => p.ScanSessions)
                .HasForeignKey(d => d.IngestJobId)
                .HasConstraintName("scan_sessions_ingest_job_id_fkey");

            entity.HasOne(d => d.OperatorUser).WithMany(p => p.ScanSessions)
                .HasForeignKey(d => d.OperatorUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("scan_sessions_operator_user_id_fkey");
        });

        modelBuilder.Entity<UserDelegation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_delegations_pkey");

            entity.ToTable("user_delegations", "ged");

            entity.HasIndex(e => e.BankId, "ix_user_delegations_bank");

            entity.HasIndex(e => e.FromUserId, "ix_user_delegations_from");

            entity.HasIndex(e => e.ToUserId, "ix_user_delegations_to");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.EndsAt).HasColumnName("ends_at");
            entity.Property(e => e.FromUserId).HasColumnName("from_user_id");
            entity.Property(e => e.Scopes)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("scopes");
            entity.Property(e => e.StartsAt).HasColumnName("starts_at");
            entity.Property(e => e.ToUserId).HasColumnName("to_user_id");

            entity.HasOne(d => d.Bank).WithMany(p => p.UserDelegations)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("user_delegations_bank_id_fkey");

            entity.HasOne(d => d.FromUser).WithMany(p => p.UserDelegationFromUsers)
                .HasForeignKey(d => d.FromUserId)
                .HasConstraintName("user_delegations_from_user_id_fkey");

            entity.HasOne(d => d.ToUser).WithMany(p => p.UserDelegationToUsers)
                .HasForeignKey(d => d.ToUserId)
                .HasConstraintName("user_delegations_to_user_id_fkey");
        });

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_profiles_pkey");

            entity.ToTable("user_profiles", "ged");

            entity.HasIndex(e => e.AgencyId, "ix_user_profiles_agency");

            entity.HasIndex(e => e.BankId, "ix_user_profiles_bank");

            entity.HasIndex(e => e.BranchId, "ix_user_profiles_branch");

            entity.HasIndex(e => new { e.BankId, e.Cin }, "ux_user_profiles_bank_cin")
                .IsUnique()
                .HasFilter("(cin IS NOT NULL)");

            entity.HasIndex(e => e.KeycloakUserId, "ux_user_profiles_keycloak_user_id").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AgencyId).HasColumnName("agency_id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.BranchId).HasColumnName("branch_id");
            entity.Property(e => e.Cin).HasColumnName("cin");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.FirstName).HasColumnName("first_name");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.KeycloakUserId).HasColumnName("keycloak_user_id");
            entity.Property(e => e.LastName).HasColumnName("last_name");
            entity.Property(e => e.Locale)
                .HasDefaultValueSql("'fr'::text")
                .HasColumnName("locale");
            entity.Property(e => e.Phone).HasColumnName("phone");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.Username).HasColumnName("username");

            entity.HasOne(d => d.Agency).WithMany(p => p.UserProfiles)
                .HasForeignKey(d => d.AgencyId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("user_profiles_agency_id_fkey");

            entity.HasOne(d => d.Bank).WithMany(p => p.UserProfiles)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("user_profiles_bank_id_fkey");

            entity.HasOne(d => d.Branch).WithMany(p => p.UserProfiles)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("user_profiles_branch_id_fkey");
        });

        modelBuilder.Entity<ZipArchive>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("zip_archives_pkey");

            entity.ToTable("zip_archives", "ged");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.ArchiveName).HasColumnName("archive_name");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Entries).HasColumnName("entries");
            entity.Property(e => e.IngestJobId).HasColumnName("ingest_job_id");
            entity.Property(e => e.RawStorageKey).HasColumnName("raw_storage_key");

            entity.HasOne(d => d.IngestJob).WithMany(p => p.ZipArchives)
                .HasForeignKey(d => d.IngestJobId)
                .HasConstraintName("zip_archives_ingest_job_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
