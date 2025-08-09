using LoanManagementWebApi.Models;

namespace LoanManagementWebApi.Repository
{
    public interface IUserRepository
    {
        Task<User> GetUserByEmailAsync(string email);

        Task<IEnumerable<User>> GetUsersByRoleAsync(string role); // e.g. "Customer" or "Officer"
        Task ApproveUserAsync(int userId);
        Task RejectUserAsync(int userId);

        // Assign Loan Officer for background verification
        Task AssignOfficerForBackgroundVerificationAsync(int customerId, int officerId);

        // Assign Loan Officer for loan verification
        Task AssignOfficerForLoanVerificationAsync(int loanId, int officerId);

        // Background Verification CRUD
        Task<IEnumerable<BackgroundVerification>> GetAllBackgroundVerificationsAsync();
        Task UpdateBackgroundVerificationAsync(BackgroundVerification verification);
        Task DeleteBackgroundVerificationAsync(int id);

        // Loan Verification CRUD
        Task<IEnumerable<LoanVerification>> GetAllLoanVerificationsAsync();
        Task UpdateLoanVerificationAsync(LoanVerification verification);
        Task DeleteLoanVerificationAsync(int id);

        // Help report
        Task<IEnumerable<Help>> GetAllHelpAsync();
        Task UpdateHelpAsync(Help help);

        // Feedback Questions CRUD
        Task AddFeedbackQuestionAsync(Feedback feedback);
        Task<IEnumerable<Feedback>> GetAllFeedbackQuestionsAsync();
        Task UpdateFeedbackQuestionAsync(Feedback feedback);

        // Customer feedback view
        Task<IEnumerable<Feedback>> GetCustomerFeedbackAsync();

    }
}
