namespace LoanManagementWebApi.ViewModels
{
    public class LoanManagementViewModel
    {
        public class UserViewModel
        {
            public int UserId { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty; // Admin, Customer, Officer
            public string Status { get; set; } = "Pending";
        }

        public class AssignVerificationRequestViewModel
        {
            public int CustomerId { get; set; }    // For background verification
            public int LoanId { get; set; }        // For loan verification
            public int OfficerId { get; set; }
        }


        public class UserRegisterViewModel
        {
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
        }

        public class UserLoginViewModel
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        // -----------------------
        //  Loan ViewModels
        // -----------------------
        public class LoanViewModel
        {
            public int LoanId { get; set; }
            public int CustomerId { get; set; }
            public string LoanType { get; set; } = string.Empty;
            public decimal LoanAmount { get; set; }
            public decimal InterestRate { get; set; }
            public int LoanTermMonths { get; set; }
            public string Status { get; set; } = "Pending";
            public DateTime CreatedDate { get; set; }
        }

        public class LoanCreateViewModel
        {
            public int CustomerId { get; set; }
            public string LoanType { get; set; } = string.Empty;
            public decimal LoanAmount { get; set; }
            public decimal InterestRate { get; set; }
            public int LoanTermMonths { get; set; }
        }

        public class LoanUpdateViewModel
        {
            public int LoanId { get; set; }
            public string Status { get; set; } = string.Empty; // Approved, Rejected, Completed
        }

        // -----------------------
        //  Payment ViewModels
        // -----------------------
        public class PaymentViewModel
        {
            public int PaymentId { get; set; }
            public int LoanId { get; set; }
            public decimal Amount { get; set; }
            public DateTime PaymentDate { get; set; }
        }

        public class PaymentCreateViewModel
        {
            public int LoanId { get; set; }
            public decimal Amount { get; set; }
        }
    }
}
