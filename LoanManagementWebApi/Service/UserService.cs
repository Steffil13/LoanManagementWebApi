using LoanManagementWebApi.Models;
using LoanManagementWebApi.Repository;

namespace LoanManagementWebApi.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> AuthenticateUserAsync(string email, string password)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);

            if (user == null)
                return null;

            // For demo, assuming PasswordHash stores plain password (not secure!)
            // Ideally compare hashed passwords here
            if (user.PasswordHash == password)
                return user;

            return null;
        }

        public Task ApproveUserAsync(int userId) => _userRepository.ApproveUserAsync(userId);

        public Task RejectUserAsync(int userId) => _userRepository.RejectUserAsync(userId);

        public Task<IEnumerable<User>> GetUsersByRoleAsync(string role) => _userRepository.GetUsersByRoleAsync(role);

        public Task AssignOfficerForBackgroundVerificationAsync(int customerId, int officerId) =>
            _userRepository.AssignOfficerForBackgroundVerificationAsync(customerId, officerId);

        public Task AssignOfficerForLoanVerificationAsync(int loanId, int officerId) =>
            _userRepository.AssignOfficerForLoanVerificationAsync(loanId, officerId);

        public Task<IEnumerable<BackgroundVerification>> GetAllBackgroundVerificationsAsync() =>
            _userRepository.GetAllBackgroundVerificationsAsync();

        public Task UpdateBackgroundVerificationAsync(BackgroundVerification verification) =>
            _userRepository.UpdateBackgroundVerificationAsync(verification);

        public Task DeleteBackgroundVerificationAsync(int id) =>
            _userRepository.DeleteBackgroundVerificationAsync(id);

        public Task<IEnumerable<LoanVerification>> GetAllLoanVerificationsAsync() =>
            _userRepository.GetAllLoanVerificationsAsync();

        public Task UpdateLoanVerificationAsync(LoanVerification verification) =>
            _userRepository.UpdateLoanVerificationAsync(verification);

        public Task DeleteLoanVerificationAsync(int id) =>
            _userRepository.DeleteLoanVerificationAsync(id);

        public Task<IEnumerable<Help>> GetAllHelpAsync() =>
            _userRepository.GetAllHelpAsync();

        public Task UpdateHelpAsync(Help help) =>
            _userRepository.UpdateHelpAsync(help);

        public Task AddFeedbackQuestionAsync(Feedback feedback) =>
            _userRepository.AddFeedbackQuestionAsync(feedback);

        public Task<IEnumerable<Feedback>> GetAllFeedbackQuestionsAsync() =>
            _userRepository.GetAllFeedbackQuestionsAsync();

        public Task UpdateFeedbackQuestionAsync(Feedback feedback) =>
            _userRepository.UpdateFeedbackQuestionAsync(feedback);

        public Task<IEnumerable<Feedback>> GetCustomerFeedbackAsync() =>
            _userRepository.GetCustomerFeedbackAsync();
    }
}

