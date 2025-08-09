using System;
using System.Collections.Generic;

namespace LoanManagementWebApi.Models;

public partial class Loan
{
    public int LoanId { get; set; }

    public int CustomerId { get; set; }

    public string LoanType { get; set; } = null!;

    public decimal Amount { get; set; }

    public string? Status { get; set; }

    public int? AssignedOfficerId { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual User? AssignedOfficer { get; set; }

    public virtual User Customer { get; set; } = null!;

    public virtual ICollection<LoanVerification> LoanVerifications { get; set; } = new List<LoanVerification>();
}
