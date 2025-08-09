using System;
using System.Collections.Generic;

namespace LoanManagementWebApi.Models;

public partial class LoanVerification
{
    public int LoanVerificationId { get; set; }

    public int LoanId { get; set; }

    public int OfficerId { get; set; }

    public string? VerificationStatus { get; set; }

    public string? Remarks { get; set; }

    public DateTime? VerificationDate { get; set; }

    public virtual Loan Loan { get; set; } = null!;

    public virtual User Officer { get; set; } = null!;
}
