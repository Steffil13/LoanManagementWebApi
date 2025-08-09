using System;
using System.Collections.Generic;

namespace LoanManagementWebApi.Models;

public partial class BackgroundVerification
{
    public int BgVerificationId { get; set; }

    public int CustomerId { get; set; }

    public int OfficerId { get; set; }

    public string? VerificationStatus { get; set; }

    public string? Remarks { get; set; }

    public DateTime? VerificationDate { get; set; }

    public virtual User Customer { get; set; } = null!;

    public virtual User Officer { get; set; } = null!;
}
