using System;
using System.Collections.Generic;

namespace LoanManagementWebApi.Models;

public partial class Feedback
{
    public int FeedbackId { get; set; }

    public int CustomerId { get; set; }

    public string Question { get; set; } = null!;

    public string? Answer { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual User Customer { get; set; } = null!;
}
