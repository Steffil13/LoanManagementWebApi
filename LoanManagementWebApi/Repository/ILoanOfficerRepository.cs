using LoanManagementWebApi.Models;

namespace LoanManagementWebApi.Repository
{
    public interface ILoanOfficerRepository
    {
        Task<IEnumerable<Loan>> GetAssignedLoanRequestsAsync(int officerId);

        Task UpdateLoanVerificationAsync(LoanVerification loanVerification);

        Task<IEnumerable<Help>> GetHelpAsync();
    }
}
