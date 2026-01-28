using System;
using System.Threading.Tasks;
using Abp.Dependency;
using Castle.Core.Logging;
using Microsoft.AspNetCore.SignalR;
using GRC.Chat;

namespace GRC.Web.Inspection.SignalR
{
    /// <summary>
    /// SignalR Hub for NC (Non-Conformity) communications.
    /// Supports both authenticated internal users and anonymous external users.
    /// Uses SignalR Groups to broadcast messages to all users viewing the same NC.
    ///
    /// ============================================
    /// HOW TO ENABLE THIS HUB (Future Implementation)
    /// ============================================
    ///
    /// 1. Register in Startup.cs (ConfigureServices):
    ///    // Already done if using ABP SignalR, just add endpoint
    ///
    /// 2. Add endpoint in Startup.cs (Configure method, after app.UseEndpoints):
    ///    endpoints.MapHub&lt;NcCommunicationHub&gt;("/signalr-nc");
    ///
    /// 3. Update BroadcastNcCommunication in InspectionsAppService to use this hub
    ///
    /// 4. Update External Portal JavaScript to connect to this hub
    ///
    /// </summary>
    public class NcCommunicationHub : Hub, ITransientDependency
    {
        public ILogger Logger { get; set; }

        public NcCommunicationHub()
        {
            Logger = NullLogger.Instance;
        }

        /// <summary>
        /// Join a specific NC communication room/group.
        /// Called when user opens the NC details page.
        /// Group name format: nc_{inspectionId}_{ncId}
        /// </summary>
        /// <param name="inspectionId">The inspection ID</param>
        /// <param name="ncId">The NC ID (GUID)</param>
        /// <param name="isExternal">Whether this is an external user</param>
        /// <param name="accessToken">Optional access token for external users (for validation)</param>
        public async Task JoinNcRoom(int inspectionId, string ncId, bool isExternal = false, string accessToken = null)
        {
            var groupName = GetGroupName(inspectionId, ncId);
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

            var userType = isExternal ? "External" : "Internal";
            Logger.Debug($"{userType} client {Context.ConnectionId} joined NC room: {groupName}");
        }

        /// <summary>
        /// Leave a specific NC communication room/group.
        /// Called when user leaves the NC details page.
        /// </summary>
        public async Task LeaveNcRoom(int inspectionId, string ncId)
        {
            var groupName = GetGroupName(inspectionId, ncId);
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);

            Logger.Debug($"Client {Context.ConnectionId} left NC room: {groupName}");
        }

        /// <summary>
        /// Handle client disconnection - cleanup is automatic with SignalR Groups
        /// </summary>
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            Logger.Debug($"Client {Context.ConnectionId} disconnected from NC hub");
            await base.OnDisconnectedAsync(exception);
        }

        /// <summary>
        /// Get the group name for an NC
        /// </summary>
        public static string GetGroupName(int inspectionId, string ncId)
        {
            return $"nc_{inspectionId}_{ncId}";
        }
    }

    /// <summary>
    /// Service to broadcast NC communications via SignalR to all users in an NC room.
    /// This replaces the current IOnlineClientManager approach for NC-specific broadcasts.
    /// </summary>
    public interface INcCommunicationBroadcaster
    {
        /// <summary>
        /// Broadcast a new message to all users viewing a specific NC
        /// </summary>
        Task BroadcastMessage(int inspectionId, string ncId, NcCommunicationMessageDto message);

        /// <summary>
        /// Broadcast a message deletion to all users viewing a specific NC
        /// </summary>
        Task BroadcastMessageDeleted(int inspectionId, string ncId, string messageId);

        /// <summary>
        /// Broadcast a file upload to all users viewing a specific NC
        /// </summary>
        Task BroadcastFileUploaded(int inspectionId, string ncId, object fileInfo);

        /// <summary>
        /// Broadcast file status change (accepted/rejected) to all users viewing a specific NC
        /// </summary>
        Task BroadcastFileStatusChanged(int inspectionId, string ncId, string fileId, string newStatus);
    }

    /// <summary>
    /// Implementation of INcCommunicationBroadcaster using SignalR Groups
    /// </summary>
    public class NcCommunicationBroadcaster : INcCommunicationBroadcaster, ITransientDependency
    {
        private readonly IHubContext<NcCommunicationHub> _hubContext;
        public ILogger Logger { get; set; }

        public NcCommunicationBroadcaster(IHubContext<NcCommunicationHub> hubContext)
        {
            _hubContext = hubContext;
            Logger = NullLogger.Instance;
        }

        /// <summary>
        /// Broadcast a new message to all users viewing a specific NC
        /// </summary>
        public async Task BroadcastMessage(int inspectionId, string ncId, NcCommunicationMessageDto message)
        {
            try
            {
                var groupName = NcCommunicationHub.GetGroupName(inspectionId, ncId);
                await _hubContext.Clients.Group(groupName).SendAsync("receiveNcMessage", message);
                Logger.Debug($"Broadcasted message to NC room: {groupName}");
            }
            catch (Exception ex)
            {
                Logger.Error($"Error broadcasting NC message: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Broadcast a message deletion to all users viewing a specific NC
        /// </summary>
        public async Task BroadcastMessageDeleted(int inspectionId, string ncId, string messageId)
        {
            try
            {
                var groupName = NcCommunicationHub.GetGroupName(inspectionId, ncId);
                await _hubContext.Clients.Group(groupName).SendAsync("receiveNcMessageDeleted", new { messageId });
                Logger.Debug($"Broadcasted message deletion to NC room: {groupName}");
            }
            catch (Exception ex)
            {
                Logger.Error($"Error broadcasting NC message deletion: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Broadcast a file upload to all users viewing a specific NC
        /// </summary>
        public async Task BroadcastFileUploaded(int inspectionId, string ncId, object fileInfo)
        {
            try
            {
                var groupName = NcCommunicationHub.GetGroupName(inspectionId, ncId);
                await _hubContext.Clients.Group(groupName).SendAsync("receiveNcFileUploaded", fileInfo);
                Logger.Debug($"Broadcasted file upload to NC room: {groupName}");
            }
            catch (Exception ex)
            {
                Logger.Error($"Error broadcasting NC file upload: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Broadcast file status change (accepted/rejected) to all users viewing a specific NC
        /// </summary>
        public async Task BroadcastFileStatusChanged(int inspectionId, string ncId, string fileId, string newStatus)
        {
            try
            {
                var groupName = NcCommunicationHub.GetGroupName(inspectionId, ncId);
                await _hubContext.Clients.Group(groupName).SendAsync("receiveNcFileStatusChanged", new { fileId, status = newStatus });
                Logger.Debug($"Broadcasted file status change to NC room: {groupName}");
            }
            catch (Exception ex)
            {
                Logger.Error($"Error broadcasting NC file status change: {ex.Message}", ex);
            }
        }
    }
}
