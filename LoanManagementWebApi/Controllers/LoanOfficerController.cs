using LoanManagementWebApi.Models;
using LoanManagementWebApi.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanOfficerController : ControllerBase
    {
        private readonly ILoanOfficerService _loanOfficerService;

        public LoanOfficerController(ILoanOfficerService loanOfficerService)
        {
            _loanOfficerService = loanOfficerService;
        }

        // GET: api/LoanOfficer/assigned-loans/{officerId}
        [HttpGet("assigned-loans/{officerId}")]
        public async Task<IActionResult> GetAssignedLoanRequests(int officerId)
        {
            var loans = await _loanOfficerService.GetAssignedLoanRequestsAsync(officerId);
            return Ok(loans);
        }

        // PUT: api/LoanOfficer/loan-verifications
        [HttpPut("loan-verifications")]
        public async Task<IActionResult> UpdateLoanVerification([FromBody] LoanVerification loanVerification)
        {
            await _loanOfficerService.UpdateLoanVerificationAsync(loanVerification);
            return NoContent();
        }

        // GET: api/LoanOfficer/help
        [HttpGet("help")]
        public async Task<IActionResult> GetHelp()
        {
            var helps = await _loanOfficerService.GetHelpAsync();
            return Ok(helps);
        }
    }
}
