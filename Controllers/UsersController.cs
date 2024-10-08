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
            var supervisor_role_id = "88e855de-fae5-45d6-8f4d-28be4db83d7a";
            // Invitar al usuario y obtener la invitación (y userId)
            var invitation = await _graphService.InviteUser(inviteeEmail, redirectUrl);

            // Obtener el ID del usuario invitado usando el nuevo método en el servicio
            var user = await _graphService.GetUserByEmailAsync(inviteeEmail);

            

            if (user != null)
            {
                // Asignar el AppRole al usuario
                await _graphService.AssignAppRoleToUserAsync(user.Id, supervisor_role_id);
            }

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