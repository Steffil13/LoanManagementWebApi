using LoanManagementWebApi.Models;

namespace LoanManagementWebApi.Repository
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<Loan>> GetLoansByCustomerIdAsync(int customerId);

        Task AddLoanAsync(Loan loan);

        Task<IEnumerable<Help>> GetHelpAsync();

        Task AddFeedbackAsync(Feedback feedback);
    }
}
