namespace GedBanque.Domain.Enums.Loans;

public enum LoanStatus
{
    Draft = 1,
    Submitted = 2,
    KycCompliance = 3,
    RiskAnalysis = 4,
    Committee = 5,
    Contracting = 6,
    Disbursed = 7,
    Closed = 8,
    Rejected = 9
}
