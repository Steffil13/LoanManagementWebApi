using LoanManagementWebApi.Models;
using LoanManagementWebApi.Repository;

namespace LoanManagementWebApi.Service
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public Task AddFeedbackAsync(Feedback feedback)
        {
            return _customerRepository.AddFeedbackAsync(feedback);
        }

        public Task AddLoanAsync(Loan loan)
        {
            // You can add validation here if needed
            return _customerRepository.AddLoanAsync(loan);
        }

        public Task<IEnumerable<Help>> GetHelpAsync()
        {
            return _customerRepository.GetHelpAsync();
        }

        public Task<IEnumerable<Loan>> GetLoansByCustomerIdAsync(int customerId)
        {
            return _customerRepository.GetLoansByCustomerIdAsync(customerId);
        }
    }
}
