using LoanManagementWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementWebApi.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly LoanManagementDbContext _context;

        public CustomerRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public async Task AddLoanAsync(Loan loan)
        {
            await _context.Loans.AddAsync(loan);
            await _context.SaveChangesAsync();
        }

        public async Task AddFeedbackAsync(Feedback feedback)
        {
            await _context.Set<Feedback>().AddAsync(feedback);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Help>> GetHelpAsync()
        {
            return await _context.Set<Help>().ToListAsync();
        }

        public async Task<IEnumerable<Loan>> GetLoansByCustomerIdAsync(int customerId)
        {
            return await _context.Loans
                .Where(l => l.CustomerId == customerId)
                .ToListAsync();
        }
    }
}

