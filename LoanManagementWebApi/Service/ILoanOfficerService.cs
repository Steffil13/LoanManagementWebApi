using LoanManagementWebApi.Models;

namespace LoanManagementWebApi.Service
{
    public interface ILoanOfficerService
    {
        Task<IEnumerable<Loan>> GetAssignedLoanRequestsAsync(int officerId);

        Task UpdateLoanVerificationAsync(LoanVerification loanVerification);

        Task<IEnumerable<Help>> GetHelpAsync();
    }
}
