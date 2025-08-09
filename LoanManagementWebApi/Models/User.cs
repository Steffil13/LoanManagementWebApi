using System;
using System.Collections.Generic;

namespace LoanManagementWebApi.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string? Status { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual ICollection<BackgroundVerification> BackgroundVerificationCustomers { get; set; } = new List<BackgroundVerification>();

    public virtual ICollection<BackgroundVerification> BackgroundVerificationOfficers { get; set; } = new List<BackgroundVerification>();

    public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

    public virtual ICollection<Loan> LoanAssignedOfficers { get; set; } = new List<Loan>();

    public virtual ICollection<Loan> LoanCustomers { get; set; } = new List<Loan>();

    public virtual ICollection<LoanVerification> LoanVerifications { get; set; } = new List<LoanVerification>();
}
