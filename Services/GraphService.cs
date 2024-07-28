using Azure.Identity;
using Microsoft.Graph;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Graph.Models;

namespace sgp_api.Services
{
    public interface IGraphService
    {
        Task<IEnumerable<User>> GetUsersAsync();
        Task AssignUserToRoleAsync(string userId, string roleId);
        Task<User> CreateUserAsync(string displayName, string mailNickname, string userPrincipalName, string password);
        Task RemoveUserFromRoleAsync(string userId, string roleId);
        Task InviteUserAsync(string inviteeEmail, string redirectUrl);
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

        public async Task InviteUserAsync(string inviteeEmail, string redirectUrl)
        {
            var invitation = new Invitation
            {
                InvitedUserEmailAddress = inviteeEmail,
                InviteRedirectUrl = redirectUrl,
                SendInvitationMessage = true,
                InvitedUserMessageInfo = new InvitedUserMessageInfo
                {
                    CustomizedMessageBody = "You are invited to join our organization!"
                }
            };

            await _graphClient.Invitations.PostAsync(invitation);
        }
    }
}