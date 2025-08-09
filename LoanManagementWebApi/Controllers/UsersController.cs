using LoanManagementWebApi.Models;
using LoanManagementWebApi.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static LoanManagementWebApi.ViewModels.LoanManagementViewModel;

namespace LoanManagementWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: api/User/users/{role}
        [HttpGet("users/{role}")]
        public async Task<IActionResult> GetUsersByRole(string role)
        {
            var users = await _userService.GetUsersByRoleAsync(role);
            return Ok(users);
        }

        // PUT: api/User/users/approve/{userId}
        [HttpPut("users/approve/{userId}")]
        public async Task<IActionResult> ApproveUser(int userId)
        {
            await _userService.ApproveUserAsync(userId);
            return NoContent();
        }

        // PUT: api/User/users/reject/{userId}
        [HttpPut("users/reject/{userId}")]
        public async Task<IActionResult> RejectUser(int userId)
        {
            await _userService.RejectUserAsync(userId);
            return NoContent();
        }

        // POST: api/User/assign-background-verification
        [HttpPost("assign-background-verification")]
        public async Task<IActionResult> AssignBackgroundVerification([FromBody] AssignVerificationRequestViewModel request)
        {
            await _userService.AssignOfficerForBackgroundVerificationAsync(request.CustomerId, request.OfficerId);
            return Ok();
        }

        // POST: api/User/assign-loan-verification
        [HttpPost("assign-loan-verification")]
        public async Task<IActionResult> AssignLoanVerification([FromBody] AssignVerificationRequestViewModel request)
        {
            await _userService.AssignOfficerForLoanVerificationAsync(request.LoanId, request.OfficerId);
            return Ok();
        }

        // GET: api/User/background-verifications
        [HttpGet("background-verifications")]
        public async Task<IActionResult> GetBackgroundVerifications()
        {
            var list = await _userService.GetAllBackgroundVerificationsAsync();
            return Ok(list);
        }

        // PUT: api/User/background-verifications/{id}
        [HttpPut("background-verifications/{id}")]
        public async Task<IActionResult> UpdateBackgroundVerification(int id, [FromBody] BackgroundVerification verification)
        {
            if (id != verification.BgVerificationId) return BadRequest();

            await _userService.UpdateBackgroundVerificationAsync(verification);
            return NoContent();
        }

        // DELETE: api/User/background-verifications/{id}
        [HttpDelete("background-verifications/{id}")]
        public async Task<IActionResult> DeleteBackgroundVerification(int id)
        {
            await _userService.DeleteBackgroundVerificationAsync(id);
            return NoContent();
        }

        // GET: api/User/loan-verifications
        [HttpGet("loan-verifications")]
        public async Task<IActionResult> GetLoanVerifications()
        {
            var list = await _userService.GetAllLoanVerificationsAsync();
            return Ok(list);
        }

        // PUT: api/User/loan-verifications/{id}
        [HttpPut("loan-verifications/{id}")]
        public async Task<IActionResult> UpdateLoanVerification(int id, [FromBody] LoanVerification verification)
        {
            if (id != verification.LoanVerificationId) return BadRequest();

            await _userService.UpdateLoanVerificationAsync(verification);
            return NoContent();
        }

        // DELETE: api/User/loan-verifications/{id}
        [HttpDelete("loan-verifications/{id}")]
        public async Task<IActionResult> DeleteLoanVerification(int id)
        {
            await _userService.DeleteLoanVerificationAsync(id);
            return NoContent();
        }

        // GET: api/User/help
        [HttpGet("help")]
        public async Task<IActionResult> GetHelp()
        {
            var helps = await _userService.GetAllHelpAsync();
            return Ok(helps);
        }

        // PUT: api/User/help/{id}
        [HttpPut("help/{id}")]
        public async Task<IActionResult> UpdateHelp(int id, [FromBody] Help help)
        {
            if (id != help.HelpId) return BadRequest();

            await _userService.UpdateHelpAsync(help);
            return NoContent();
        }

        // POST: api/User/feedback-questions
        [HttpPost("feedback-questions")]
        public async Task<IActionResult> AddFeedbackQuestion([FromBody] Feedback feedback)
        {
            await _userService.AddFeedbackQuestionAsync(feedback);
            return Ok();
        }

        // GET: api/User/feedback-questions
        [HttpGet("feedback-questions")]
        public async Task<IActionResult> GetFeedbackQuestions()
        {
            var questions = await _userService.GetAllFeedbackQuestionsAsync();
            return Ok(questions);
        }

        // PUT: api/User/feedback-questions/{id}
        [HttpPut("feedback-questions/{id}")]
        public async Task<IActionResult> UpdateFeedbackQuestion(int id, [FromBody] Feedback feedback)
        {
            if (id != feedback.FeedbackId) return BadRequest();

            await _userService.UpdateFeedbackQuestionAsync(feedback);
            return NoContent();
        }

        // GET: api/User/customer-feedback
        [HttpGet("customer-feedback")]
        public async Task<IActionResult> GetCustomerFeedback()
        {
            var feedbacks = await _userService.GetCustomerFeedbackAsync();
            return Ok(feedbacks);
        }
    }
}
