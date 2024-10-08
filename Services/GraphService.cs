using Azure.Identity;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Win32;

namespace sgp_api.Services
{
    public interface IGraphService
    {
        Task<IEnumerable<User>> GetUsersAsync();
        Task AssignUserToRoleAsync(string userId, string roleId);
        Task<User> CreateUserAsync(string displayName, string mailNickname, string userPrincipalName, string password);
        Task RemoveUserFromRoleAsync(string userId, string roleId);
        Task<Invitation> InviteUser(string inviteeEmail, string redirectUrl);
        Task<IEnumerable<string>> GetUserRolesAsync(string userId);
        Task AssignAppRoleToUserAsync(string userId, string roleId);
        Task<List<AppRole>> GetRolesAsync();
        Task<User> GetUserByEmailAsync(string email);
    }

    public class GraphService : IGraphService
    {
        private readonly IConfiguration _configuration;
        private readonly GraphServiceClient _graphClient;

        public GraphService(IConfiguration configuration)
        {
            _configuration = configuration;

            var clientId = _configuration["AzureAd:ClientId"];
            var tenantId = _configuration["AzureAd:TenantId"];
            var clientSecret = _configuration["AzureAd:ClientSecret"];

            var clientSecretCredential = new ClientSecretCredential(tenantId, clientId, clientSecret);
            _graphClient = new GraphServiceClient(clientSecretCredential, new[] { "https://graph.microsoft.com/.default" });
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            var users = await _graphClient.Users
                .GetAsync(requestConfiguration =>
                {
                    requestConfiguration.QueryParameters.Filter = $"mail eq '{email}'";
                });

            return users?.Value?.FirstOrDefault();
        }

        public async Task<IEnumerable<User>> GetUsersAsync()
        {
            var users = await _graphClient.Users.GetAsync();
            return users.Value;
        }

        public async Task AssignUserToRoleAsync(string userId, string roleId)
        {
            var reference = new ReferenceCreate
            {
                OdataId = $"https://graph.microsoft.com/v1.0/directoryObjects/{userId}"
            };

            await _graphClient.DirectoryRoles[roleId].Members.Ref.PostAsync(reference);
        }

        public async Task RemoveUserFromRoleAsync(string userId, string roleId)
        {
            await _graphClient.DirectoryRoles[roleId].Members[userId].Ref.DeleteAsync();
        }

        public async Task<User> CreateUserAsync(string displayName, string mailNickname, string userPrincipalName, string password)
        {
            var user = new User
            {
                AccountEnabled = true,
                DisplayName = displayName,
                MailNickname = mailNickname,
                UserPrincipalName = userPrincipalName,
                PasswordProfile = new PasswordProfile
                {
                    ForceChangePasswordNextSignIn = true,
                    Password = password
                }
            };

            return await _graphClient.Users.PostAsync(user);
        }

        public async Task<Invitation> InviteUser(string inviteeEmail, string redirectUrl)
        {
            // Invitar al usuario
            var invitation = new Invitation
            {
                InvitedUserEmailAddress = inviteeEmail,
                InviteRedirectUrl = redirectUrl,
                SendInvitationMessage = true,
                InvitedUserMessageInfo = new InvitedUserMessageInfo
                {
                    CustomizedMessageBody = @"
            ¡Hola!

            Nos complace invitarle a unirse a nuestra plataforma de Gestión de Proveedores(SGP).
            A través de esta plataforma podrá gestionar proveedores, órdenes de compra y más.

            Para completar su registro, por favor haga clic en el enlace.

            Si tiene alguna pregunta o necesita ayuda, no dude en contactarnos.

            ¡Bienvenido al equipo!

            Atentamente,
            El equipo de SGP"
                }
            };

            var result = await _graphClient.Invitations.PostAsync(invitation);

            return result;
        }

        public async Task AssignAppRoleToUserAsync(string userId, string roleId)
        {
            var appId = _configuration["AzureAd:ClientId"];
            var appRoleAssignment = new AppRoleAssignment
            {

                PrincipalId = Guid.Parse(userId),  // El ID del usuario
                ResourceId = Guid.Parse(appId),    // El ID de la aplicación
                AppRoleId = Guid.Parse(roleId)     // El ID del rol de la aplicación
            };

            await _graphClient.Users[userId].AppRoleAssignments
                .PostAsync(appRoleAssignment);
        }




        // Método para obtener los roles del usuario
        public async Task<IEnumerable<string>> GetUserRolesAsync(string userId)
        {
            var clientId = _configuration["AzureAd:ClientId"];
            // Obtener las asignaciones de roles del usuario
            var appRoleAssignments = await _graphClient.Users[userId].AppRoleAssignments.GetAsync();
            var roles = new List<string>();

            // Obtener las aplicaciones registradas (filtrando por appId)
            var apps = await _graphClient.Applications
                                         .GetAsync();

            // Filtrar la aplicación específica por su ID (reemplaza con tu "AppId")
            var app = apps.Value.FirstOrDefault(a => a.AppId == clientId);

            // Filtrar la aplicación específica por su ID (reemplaza con tu "AppId")

            if (app == null)
            {
                throw new Exception("Application not found.");
            }

            // Obtener los AppRoles definidos en la aplicación
            var appRoles = app.AppRoles;

            // Asignar los nombres de los AppRoles a los que pertenece el usuario
            foreach (var assignment in appRoleAssignments.Value)
            {
                if (assignment.AppRoleId.HasValue && assignment.AppRoleId.Value != Guid.Empty)
                {
                    var appRole = appRoles.FirstOrDefault(r => r.Id == assignment.AppRoleId);
                    if (appRole != null)
                    {
                        roles.Add(appRole.Value); // Valor del role
                    }
                }
            }

            return roles;
        }

        public async Task<List<AppRole>> GetRolesAsync()
        {
            var appRoles = await _graphClient.Applications
                .GetAsync();

            var application = appRoles.Value.FirstOrDefault(app => app.AppId == _configuration["AzureAd:ClientId"]);
            return application?.AppRoles?.ToList() ?? new List<AppRole>();
        }



    }
}