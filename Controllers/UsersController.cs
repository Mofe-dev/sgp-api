using Microsoft.AspNetCore.Mvc;
using sgp_api.Services;
using System.Threading.Tasks;

namespace sgp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IGraphService _graphService;
        private readonly IEmailService _emailService;

        public UsersController(IGraphService graphService, IEmailService emailService)
        {
            _graphService = graphService;
            _emailService = emailService;
        }

        [HttpGet]
        [Route("getUsers")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _graphService.GetUsersAsync();
            return Ok(users);
        }

        [HttpPost]
        [Route("createUser")]
        public async Task<IActionResult> CreateUser([FromForm] string displayName, [FromForm] string mailNickname, [FromForm] string userPrincipalName, [FromForm] string password)
        {
            var user = await _graphService.CreateUserAsync(displayName, mailNickname, userPrincipalName, password);

            // Send welcome email
            await _emailService.SendWelcomeEmailAsync(user.Mail, user.DisplayName, password);

            return Ok(user);
        }


        [HttpPost]
        [Route("inviteUser")]
        public async Task<IActionResult> InviteUser([FromForm] string inviteeEmail, [FromForm] string redirectUrl)
        {
            await _graphService.InviteUserAsync(inviteeEmail, redirectUrl);
            return Ok();
        }


        [HttpPost]
        [Route("assignRole")]
        public async Task<IActionResult> AssignUserToRole(string userId, string roleId)
        {
            await _graphService.AssignUserToRoleAsync(userId, roleId);
            return Ok();
        }

        [HttpPost]
        [Route("removeRole")]
        public async Task<IActionResult> RemoveUserFromRole(string userId, string roleId)
        {
            await _graphService.RemoveUserFromRoleAsync(userId, roleId);
            return Ok();
        }
    }
}