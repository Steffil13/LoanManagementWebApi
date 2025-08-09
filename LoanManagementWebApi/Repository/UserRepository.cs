using LoanManagementWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementWebApi.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly LoanManagementDbContext _context;

        public UserRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task ApproveUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.Status = "Approved";
                await _context.SaveChangesAsync();
            }
        }

        public async Task RejectUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.Status = "Rejected";
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<User>> GetUsersByRoleAsync(string role)
        {
            return await _context.Users
                .Where(u => u.Role == role)
                .ToListAsync();
        }

        public async Task AssignOfficerForBackgroundVerificationAsync(int customerId, int officerId)
        {
            var existingVerification = await _context.BackgroundVerifications
                .FirstOrDefaultAsync(bv => bv.CustomerId == customerId);

            if (existingVerification == null)
            {
                var newVerification = new BackgroundVerification
                {
                    CustomerId = customerId,
                    OfficerId = officerId,
                    VerificationStatus = "Pending"
                };
                await _context.BackgroundVerifications.AddAsync(newVerification);
            }
            else
            {
                existingVerification.OfficerId = officerId;
                existingVerification.VerificationStatus = "Pending";
            }
            await _context.SaveChangesAsync();
        }

        public async Task AssignOfficerForLoanVerificationAsync(int loanId, int officerId)
        {
            var existingVerification = await _context.LoanVerifications
                .FirstOrDefaultAsync(lv => lv.LoanId == loanId);

            if (existingVerification == null)
            {
                var newVerification = new LoanVerification
                {
                    LoanId = loanId,
                    OfficerId = officerId,
                    VerificationStatus = "Pending"
                };
                await _context.LoanVerifications.AddAsync(newVerification);
            }
            else
            {
                existingVerification.OfficerId = officerId;
                existingVerification.VerificationStatus = "Pending";
            }
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<BackgroundVerification>> GetAllBackgroundVerificationsAsync()
        {
            return await _context.BackgroundVerifications
                .Include(bv => bv.Customer)
                .Include(bv => bv.Officer)
                .ToListAsync();
        }

        public async Task UpdateBackgroundVerificationAsync(BackgroundVerification verification)
        {
            _context.BackgroundVerifications.Update(verification);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBackgroundVerificationAsync(int id)
        {
            var entity = await _context.BackgroundVerifications.FindAsync(id);
            if (entity != null)
            {
                _context.BackgroundVerifications.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<LoanVerification>> GetAllLoanVerificationsAsync()
        {
            return await _context.LoanVerifications
                .Include(lv => lv.Loan)
                .Include(lv => lv.Officer)
                .ToListAsync();
        }

        public async Task UpdateLoanVerificationAsync(LoanVerification verification)
        {
            _context.LoanVerifications.Update(verification);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteLoanVerificationAsync(int id)
        {
            var entity = await _context.LoanVerifications.FindAsync(id);
            if (entity != null)
            {
                _context.LoanVerifications.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Help>> GetAllHelpAsync()
        {
            return await _context.Set<Help>().ToListAsync();
        }

        public async Task UpdateHelpAsync(Help help)
        {
            _context.Set<Help>().Update(help);
            await _context.SaveChangesAsync();
        }

        public async Task AddFeedbackQuestionAsync(Feedback feedback)
        {
            await _context.Set<Feedback>().AddAsync(feedback);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Feedback>> GetAllFeedbackQuestionsAsync()
        {
            // Assuming feedback questions are stored in Feedback table with null or empty answers
            return await _context.Set<Feedback>()
                .Where(f => f.Answer == null || f.Answer == "")
                .ToListAsync();
        }

        public async Task UpdateFeedbackQuestionAsync(Feedback feedback)
        {
            _context.Set<Feedback>().Update(feedback);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Feedback>> GetCustomerFeedbackAsync()
        {
            // Assuming customer feedback means entries with non-empty answers
            return await _context.Set<Feedback>()
                .Where(f => !string.IsNullOrEmpty(f.Answer))
                .ToListAsync();
        }
    }
}
