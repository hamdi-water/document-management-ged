using System;
using System.Collections.Generic;

namespace GedBanque.Infrastructure.Persistence.DbFirst.Entities;

public partial class DocumentVersion
{
    public Guid Id { get; set; }

    public Guid DocumentId { get; set; }

    public int VersionNumber { get; set; }

    public short StorageProvider { get; set; }

    public string StorageKey { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public string MimeType { get; set; } = null!;

    public long FileSize { get; set; }

    public string Sha256 { get; set; } = null!;

    public bool IsTextPdf { get; set; }

    public short OcrStatus { get; set; }

    public short ExtractionStatus { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid? CreatedByUserId { get; set; }

    public string MetadataJson { get; set; } = null!;

    public virtual UserProfile? CreatedByUser { get; set; }

    public virtual Document Document { get; set; } = null!;

    public virtual ICollection<DocumentAccessLog> DocumentAccessLogs { get; set; } = new List<DocumentAccessLog>();

    public virtual ICollection<DocumentIndexEntry> DocumentIndexEntries { get; set; } = new List<DocumentIndexEntry>();

    public virtual DocumentPreview? DocumentPreview { get; set; }

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    public virtual ICollection<ExtractionResult> ExtractionResults { get; set; } = new List<ExtractionResult>();

    public virtual OcrResult? OcrResult { get; set; }

    public virtual ScanQualityAssessment? ScanQualityAssessment { get; set; }
}
