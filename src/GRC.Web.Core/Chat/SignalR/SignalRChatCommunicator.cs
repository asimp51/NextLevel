using System.Collections.Generic;
using System.Threading.Tasks;
using Abp;
using Abp.Dependency;
using Abp.ObjectMapping;
using Abp.RealTime;
using Castle.Core.Logging;
using Microsoft.AspNetCore.SignalR;
using GRC.Chat;
using GRC.Chat.Dto;
using GRC.Friendships;
using GRC.Friendships.Dto;
using GRC.Common.Dtos;
using GRC.Common;
using System;
using GRC.WorkManagement.Dtos;

namespace GRC.Web.Chat.SignalR
{
    public class SignalRChatCommunicator : IChatCommunicator, ITransientDependency
    {
        /// <summary>
        /// Reference to the logger.
        /// </summary>
        public ILogger Logger { get; set; }

        private readonly IObjectMapper _objectMapper;

        private readonly IHubContext<ChatHub> _chatHub;

        public SignalRChatCommunicator(
            IObjectMapper objectMapper,
            IHubContext<ChatHub> chatHub)
        {
            _objectMapper = objectMapper;
            _chatHub = chatHub;
            Logger = NullLogger.Instance;
        }

        public async Task SendMessageToClient(IReadOnlyList<IOnlineClient> clients, ChatMessage message)
        {
            foreach (var client in clients)
            {
                var signalRClient = GetSignalRClientOrNull(client);
                if (signalRClient == null)
                {
                    return;
                }

                await signalRClient.SendAsync("getChatMessage", _objectMapper.Map<ChatMessageDto>(message));
            }
        }

        public async Task SendMessageToAll(IReadOnlyList<IOnlineClient> clients, GetApplicationCommentsForViewDto message)
        {
            foreach (var client in clients)
            {
                var signalRClient = GetSignalRClientOrNull(client);
                if (signalRClient == null)
                {
                    return;
                }
                try
                {
                    await signalRClient.SendAsync("getAllChatMessage", message);
                }
                catch(Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task UpdateApproverCount(IReadOnlyList<IOnlineClient> clients, ApprovalDetails message)
        {
            foreach (var client in clients)
            {
                var signalRClient = GetSignalRClientOrNull(client);
                if (signalRClient == null)
                {
                    return;
                }
                try
                {
                    await signalRClient.SendAsync("getApprovalCount", message);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }


        public async Task SendFriendshipRequestToClient(IReadOnlyList<IOnlineClient> clients, Friendship friendship, bool isOwnRequest, bool isFriendOnline)
        {
            foreach (var client in clients)
            {
                var signalRClient = GetSignalRClientOrNull(client);
                if (signalRClient == null)
                {
                    return;
                }

                var friendshipRequest = _objectMapper.Map<FriendDto>(friendship);
                friendshipRequest.IsOnline = isFriendOnline;

                await signalRClient.SendAsync("getFriendshipRequest", friendshipRequest, isOwnRequest);
            }
        }

        public async Task SendUserConnectionChangeToClients(IReadOnlyList<IOnlineClient> clients, UserIdentifier user, bool isConnected)
        {
            foreach (var client in clients)
            {
                var signalRClient = GetSignalRClientOrNull(client);
                if (signalRClient == null)
                {
                    continue;
                }

                await signalRClient.SendAsync("getUserConnectNotification", user, isConnected);
            }
        }

        public async Task SendUserStateChangeToClients(IReadOnlyList<IOnlineClient> clients, UserIdentifier user, FriendshipState newState)
        {
            foreach (var client in clients)
            {
                var signalRClient = GetSignalRClientOrNull(client);
                if (signalRClient == null)
                {
                    continue;
                }

                await signalRClient.SendAsync("getUserStateChange", user, newState);
            }
        }

        public async Task SendAllUnreadMessagesOfUserReadToClients(IReadOnlyList<IOnlineClient> clients, UserIdentifier user)
        {
            foreach (var client in clients)
            {
                var signalRClient = GetSignalRClientOrNull(client);
                if (signalRClient == null)
                {
                    continue;
                }

                await signalRClient.SendAsync("getallUnreadMessagesOfUserRead", user);
            }
        }

        public async Task SendReadStateChangeToClients(IReadOnlyList<IOnlineClient> clients, UserIdentifier user)
        {
            foreach (var client in clients)
            {
                var signalRClient = GetSignalRClientOrNull(client);
                if (signalRClient == null)
                {
                    continue;
                }

                await signalRClient.SendAsync("getReadStateChange", user);
            }
        }

        public async Task SendAuditCommunication(IReadOnlyList<IOnlineClient> clients, AuditCommunicationMessageDto message)
        {
            foreach (var client in clients)
            {
                var signalRClient = GetSignalRClientOrNull(client);
                if (signalRClient == null)
                {
                    continue;
                }

                try
                {
                    await signalRClient.SendAsync("getAuditCommunication", message);
                }
                catch (Exception ex)
                {
                    Logger.Warn("Could not send audit communication to client: " + client.ConnectionId);
                    Logger.Warn(ex.ToString(), ex);
                }
            }
        }

        public async Task SendNcCommunication(IReadOnlyList<IOnlineClient> clients, NcCommunicationMessageDto message)
        {
            foreach (var client in clients)
            {
                var signalRClient = GetSignalRClientOrNull(client);
                if (signalRClient == null)
                {
                    continue;
                }

                try
                {
                    await signalRClient.SendAsync("getNcCommunication", message);
                }
                catch (Exception ex)
                {
                    Logger.Warn("Could not send NC communication to client: " + client.ConnectionId);
                    Logger.Warn(ex.ToString(), ex);
                }
            }
        }

        public async Task SendKPIUpdate(int kpiId, object kpiData)
        {
            try
            {
                await _chatHub.Clients.All.SendAsync("getKPIUpdate", kpiId, kpiData);
            }
            catch (Exception ex)
            {
                Logger.Warn("Could not send KPI update: " + ex.Message);
            }
        }

        public async Task SendKPIAlert(int kpiId, string alertType, string message)
        {
            try
            {
                var alertData = new
                {
                    KPIId = kpiId,
                    AlertType = alertType,
                    Message = message,
                    Timestamp = DateTime.Now
                };
                await _chatHub.Clients.All.SendAsync("getKPIAlert", alertData);
            }
            catch (Exception ex)
            {
                Logger.Warn("Could not send KPI alert: " + ex.Message);
            }
        }

        public async Task SendOrganizationKPIUpdate(long organizationUnitId, object kpiData)
        {
            try
            {
                await _chatHub.Clients.All.SendAsync("getOrganizationKPIUpdate", organizationUnitId, kpiData);
            }
            catch (Exception ex)
            {
                Logger.Warn("Could not send organization KPI update: " + ex.Message);
            }
        }

        public async Task SendKPIDashboardUpdate(object dashboardData)
        {
            try
            {
                await _chatHub.Clients.All.SendAsync("getKPIDashboardUpdate", dashboardData);
            }
            catch (Exception ex)
            {
                Logger.Warn("Could not send KPI dashboard update: " + ex.Message);
            }
        }

        private IClientProxy GetSignalRClientOrNull(IOnlineClient client)
        {
            var signalRClient = _chatHub.Clients.Client(client.ConnectionId);
            if (signalRClient == null)
            {
                Logger.Debug("Can not get chat user " + client.UserId + " from SignalR hub!");
                return null;
            }

            return signalRClient;
        }
    }
}