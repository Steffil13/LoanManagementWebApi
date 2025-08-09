using LoanManagementWebApi.Models;
using LoanManagementWebApi.Repository;

namespace LoanManagementWebApi.Service
{
    public class LoanOfficerService : ILoanOfficerService
    {
        private readonly ILoanOfficerRepository _loanOfficerRepository;

        public LoanOfficerService(ILoanOfficerRepository loanOfficerRepository)
        {
            _loanOfficerRepository = loanOfficerRepository;
        }

        public Task<IEnumerable<Loan>> GetAssignedLoanRequestsAsync(int officerId)
        {
            return _loanOfficerRepository.GetAssignedLoanRequestsAsync(officerId);
        }

        public Task UpdateLoanVerificationAsync(LoanVerification loanVerification)
        {
            return _loanOfficerRepository.UpdateLoanVerificationAsync(loanVerification);
        }

        public Task<IEnumerable<Help>> GetHelpAsync()
        {
            return _loanOfficerRepository.GetHelpAsync();
        }
    }
}
