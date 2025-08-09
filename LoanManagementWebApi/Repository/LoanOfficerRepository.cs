using LoanManagementWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementWebApi.Repository
{
    public class LoanOfficerRepository : ILoanOfficerRepository
    {
        private readonly LoanManagementDbContext _context;

        public LoanOfficerRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Loan>> GetAssignedLoanRequestsAsync(int officerId)
        {
            return await _context.Loans
                .Where(l => l.AssignedOfficerId == officerId)
                .ToListAsync();
        }

        public async Task UpdateLoanVerificationAsync(LoanVerification loanVerification)
        {
            _context.LoanVerifications.Update(loanVerification);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Help>> GetHelpAsync()
        {
            return await _context.Set<Help>().ToListAsync();
        }
    }
}
