using System;
using System.Collections.Generic;

namespace LoanManagementWebApi.Models;

public partial class Help
{
    public int HelpId { get; set; }

    public string Question { get; set; } = null!;

    public string? Answer { get; set; }

    public DateTime? CreatedDate { get; set; }
}
