using System.Collections.Generic;
using System.Threading.Tasks;
using Abp;
using Abp.RealTime;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.Friendships;
using GRC.WorkManagement.Dtos;

namespace GRC.Chat
{
    public class NullChatCommunicator : IChatCommunicator
    {
        public async Task SendMessageToClient(IReadOnlyList<IOnlineClient> clients, ChatMessage message)
        {
            await Task.CompletedTask;
        }

        public async Task SendMessageToAll(IReadOnlyList<IOnlineClient> clients, GetApplicationCommentsForViewDto message)
        {
            await Task.CompletedTask;
        }

        public async Task UpdateApproverCount(IReadOnlyList<IOnlineClient> clients, ApprovalDetails message)
        {
            await Task.CompletedTask;
        }

        public async Task SendFriendshipRequestToClient(IReadOnlyList<IOnlineClient> clients, Friendship friend, bool isOwnRequest, bool isFriendOnline)
        {
            await Task.CompletedTask;
        }

        public async Task SendUserConnectionChangeToClients(IReadOnlyList<IOnlineClient> clients, UserIdentifier user, bool isConnected)
        {
            await Task.CompletedTask;
        }

        public async Task SendUserStateChangeToClients(IReadOnlyList<IOnlineClient> clients, UserIdentifier user, FriendshipState newState)
        {
            await Task.CompletedTask;
        }

        public async Task SendAllUnreadMessagesOfUserReadToClients(IReadOnlyList<IOnlineClient> clients, UserIdentifier user)
        {
            await Task.CompletedTask;
        }

        public async Task SendReadStateChangeToClients(IReadOnlyList<IOnlineClient> clients, UserIdentifier user)
        {
            await Task.CompletedTask;
        }

        public async Task SendAuditCommunication(IReadOnlyList<IOnlineClient> clients, AuditCommunicationMessageDto message)
        {
            await Task.CompletedTask;
        }

        public async Task SendNcCommunication(IReadOnlyList<IOnlineClient> clients, NcCommunicationMessageDto message)
        {
            await Task.CompletedTask;
        }

        public async Task SendKPIUpdate(int kpiId, object kpiData)
        {
            await Task.CompletedTask;
        }

        public async Task SendKPIAlert(int kpiId, string alertType, string message)
        {
            await Task.CompletedTask;
        }

        public async Task SendOrganizationKPIUpdate(long organizationUnitId, object kpiData)
        {
            await Task.CompletedTask;
        }

        public async Task SendKPIDashboardUpdate(object dashboardData)
        {
            await Task.CompletedTask;
        }
    }
}