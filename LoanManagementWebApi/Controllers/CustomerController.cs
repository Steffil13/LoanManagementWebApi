using LoanManagementWebApi.Models;
using LoanManagementWebApi.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET: api/Customer/loans/{customerId}
        [HttpGet("loans/{customerId}")]
        public async Task<IActionResult> GetLoanRequests(int customerId)
        {
            var loans = await _customerService.GetLoansByCustomerIdAsync(customerId);
            return Ok(loans);
        }

        // POST: api/Customer/loans
        [HttpPost("loans")]
        public async Task<IActionResult> ApplyLoan([FromBody] Loan loan)
        {
            await _customerService.AddLoanAsync(loan);
            return Ok();
        }

        // GET: api/Customer/help
        [HttpGet("help")]
        public async Task<IActionResult> GetHelp()
        {
            var helps = await _customerService.GetHelpAsync();
            return Ok(helps);
        }

        // POST: api/Customer/feedback
        [HttpPost("feedback")]
        public async Task<IActionResult> AddFeedback([FromBody] Feedback feedback)
        {
            await _customerService.AddFeedbackAsync(feedback);
            return Ok();
        }
    }
}
