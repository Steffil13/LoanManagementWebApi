using LoanManagementWebApi.Models;

namespace LoanManagementWebApi.Service
{
    public interface ICustomerService
    {
        Task<IEnumerable<Loan>> GetLoansByCustomerIdAsync(int customerId);

        Task AddLoanAsync(Loan loan);

        Task<IEnumerable<Help>> GetHelpAsync();

        Task AddFeedbackAsync(Feedback feedback);
    }
}
