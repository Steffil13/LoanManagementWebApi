using LoanManagementWebApi.Models;
using static LoanManagementWebApi.ViewModels.LoanManagementViewModel;

namespace LoanManagementWebApi.Service
{
    public interface IUserService
    {
        Task<User> AuthenticateUserAsync(string email, string password);

        Task<IEnumerable<User>> GetUsersByRoleAsync(string role);
        Task ApproveUserAsync(int userId);
        Task RejectUserAsync(int userId);

        Task AssignOfficerForBackgroundVerificationAsync(int customerId, int officerId);
        Task AssignOfficerForLoanVerificationAsync(int loanId, int officerId);

        Task<IEnumerable<BackgroundVerification>> GetAllBackgroundVerificationsAsync();
        Task UpdateBackgroundVerificationAsync(BackgroundVerification verification);
        Task DeleteBackgroundVerificationAsync(int id);

        Task<IEnumerable<LoanVerification>> GetAllLoanVerificationsAsync();
        Task UpdateLoanVerificationAsync(LoanVerification verification);
        Task DeleteLoanVerificationAsync(int id);

        Task<IEnumerable<Help>> GetAllHelpAsync();
        Task UpdateHelpAsync(Help help);

        Task AddFeedbackQuestionAsync(Feedback feedback);
        Task<IEnumerable<Feedback>> GetAllFeedbackQuestionsAsync();
        Task UpdateFeedbackQuestionAsync(Feedback feedback);

        Task<IEnumerable<Feedback>> GetCustomerFeedbackAsync();
    }
}
