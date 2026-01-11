namespace GedBanque.Domain.Enums;

public enum CaseType { Loan = 1, Kyc = 2, ServiceRequest = 3, Dispute = 4, Audit = 5 }
public enum DocumentStatus { Draft = 1, Active = 2, Archived = 3, Deleted = 4 }
public enum LoanStatus { Draft = 1, Submitted = 2, Kyc = 3, Risk = 4, Committee = 5, Contracting = 6, Disbursement = 7, Closed = 8, Rejected = 9 }
public enum KycStatus { Draft = 1, InReview = 2, Locked = 3, Approved = 4, Rejected = 5 }
public enum NotificationStatus { Pending = 1, Sending = 2, Sent = 3, Failed = 4, Cancelled = 5 }
public enum ApprovalStatus { Pending = 1, Approved = 2, Rejected = 3, Cancelled = 4 }
public enum RetentionLifecycle { Active = 1, Archived = 2, PendingDisposal = 3, Disposed = 4 }
