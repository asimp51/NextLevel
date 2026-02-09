using System;
using System.Threading.Tasks;
using Abp.Dependency;
using Castle.Core.Logging;
using Microsoft.AspNetCore.SignalR;

namespace GRC.Web.InternalAudit.SignalR
{
    /// <summary>
    /// SignalR Hub for Internal Audit communications.
    /// Uses SignalR Groups to broadcast messages to all users viewing the same audit checklist question.
    ///
    /// ============================================
    /// SETUP INSTRUCTIONS
    /// ============================================
    ///
    /// 1. Add endpoint in Startup.cs (Configure method, inside app.UseEndpoints):
    ///    endpoints.MapHub<AuditCommunicationHub>("/signalr-audit");
    ///
    /// 2. Frontend connects with:
    ///    var connection = new signalR.HubConnectionBuilder()
    ///        .withUrl("/signalr-audit")
    ///        .build();
    ///
    /// </summary>
    public class AuditCommunicationHub : Hub, ITransientDependency
    {
        public ILogger Logger { get; set; }

        public AuditCommunicationHub()
        {
            Logger = NullLogger.Instance;
        }

        /// <summary>
        /// Join a specific audit question communication room/group.
        /// Called when user opens/selects a question in the conversation timeline.
        /// Group name format: audit_{checklistId}_{questionGuid}
        /// </summary>
        /// <param name="checklistId">The internal audit plan checklist ID</param>
        /// <param name="questionGuid">The question GUID</param>
        public async Task JoinAuditRoom(int checklistId, string questionGuid)
        {
            var groupName = GetGroupName(checklistId, questionGuid);
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            Logger.Debug($"Client {Context.ConnectionId} joined audit room: {groupName}");
        }

        /// <summary>
        /// Leave a specific audit question communication room/group.
        /// Called when user navigates away from the question.
        /// </summary>
        public async Task LeaveAuditRoom(int checklistId, string questionGuid)
        {
            var groupName = GetGroupName(checklistId, questionGuid);
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            Logger.Debug($"Client {Context.ConnectionId} left audit room: {groupName}");
        }

        /// <summary>
        /// Join the audit plan level room to receive notifications for all questions.
        /// Called when user opens the audit schedule page.
        /// Group name format: auditplan_{auditPlanId}
        /// </summary>
        /// <param name="auditPlanId">The internal audit plan ID</param>
        public async Task JoinAuditPlanRoom(int auditPlanId)
        {
            var groupName = GetPlanGroupName(auditPlanId);
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            Logger.Debug($"Client {Context.ConnectionId} joined audit plan room: {groupName}");
        }

        /// <summary>
        /// Leave the audit plan level room.
        /// </summary>
        public async Task LeaveAuditPlanRoom(int auditPlanId)
        {
            var groupName = GetPlanGroupName(auditPlanId);
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            Logger.Debug($"Client {Context.ConnectionId} left audit plan room: {groupName}");
        }

        /// <summary>
        /// Handle client disconnection - cleanup is automatic with SignalR Groups
        /// </summary>
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            Logger.Debug($"Client {Context.ConnectionId} disconnected from audit hub");
            await base.OnDisconnectedAsync(exception);
        }

        /// <summary>
        /// Get the group name for a specific question
        /// </summary>
        public static string GetGroupName(int checklistId, string questionGuid)
        {
            return $"audit_{checklistId}_{questionGuid}";
        }

        /// <summary>
        /// Get the group name for an audit plan (for plan-level notifications)
        /// </summary>
        public static string GetPlanGroupName(int auditPlanId)
        {
            return $"auditplan_{auditPlanId}";
        }
    }

    /// <summary>
    /// Service to broadcast audit communications via SignalR.
    /// </summary>
    public interface IAuditCommunicationBroadcaster
    {
        /// <summary>
        /// Broadcast a new message to all users viewing a specific question
        /// </summary>
        Task BroadcastMessage(int checklistId, string questionGuid, AuditCommunicationMessageDto message);

        /// <summary>
        /// Broadcast a message deletion to all users viewing a specific question
        /// </summary>
        Task BroadcastMessageDeleted(int checklistId, string questionGuid, string chatGuid);

        /// <summary>
        /// Broadcast a file upload to all users viewing a specific question
        /// </summary>
        Task BroadcastFileUploaded(int checklistId, string questionGuid, string chatGuid, AuditCommunicationFileDto fileInfo);

        /// <summary>
        /// Broadcast file status change (approved/rejected) to all users viewing a specific question
        /// </summary>
        Task BroadcastFileStatusChanged(int checklistId, string questionGuid, string chatGuid, string fileGuid, string newStatus);

        /// <summary>
        /// Broadcast a new communication started notification to the audit plan level
        /// </summary>
        Task BroadcastCommunicationStarted(int auditPlanId, int checklistId, string questionGuid, AuditCommunicationMessageDto message);

        /// <summary>
        /// Notify a specific user about a new message (for real-time notification)
        /// </summary>
        Task NotifyUser(long userId, AuditNotificationDto notification);
    }

    /// <summary>
    /// Implementation of IAuditCommunicationBroadcaster using SignalR Groups
    /// </summary>
    public class AuditCommunicationBroadcaster : IAuditCommunicationBroadcaster, ITransientDependency
    {
        private readonly IHubContext<AuditCommunicationHub> _hubContext;
        public ILogger Logger { get; set; }

        public AuditCommunicationBroadcaster(IHubContext<AuditCommunicationHub> hubContext)
        {
            _hubContext = hubContext;
            Logger = NullLogger.Instance;
        }

        /// <summary>
        /// Broadcast a new message to all users viewing a specific question
        /// </summary>
        public async Task BroadcastMessage(int checklistId, string questionGuid, AuditCommunicationMessageDto message)
        {
            try
            {
                var groupName = AuditCommunicationHub.GetGroupName(checklistId, questionGuid);
                await _hubContext.Clients.Group(groupName).SendAsync("receiveAuditMessage", message);
                Logger.Debug($"Broadcasted message to audit room: {groupName}");
            }
            catch (Exception ex)
            {
                Logger.Error($"Error broadcasting audit message: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Broadcast a message deletion to all users viewing a specific question
        /// </summary>
        public async Task BroadcastMessageDeleted(int checklistId, string questionGuid, string chatGuid)
        {
            try
            {
                var groupName = AuditCommunicationHub.GetGroupName(checklistId, questionGuid);
                await _hubContext.Clients.Group(groupName).SendAsync("receiveAuditMessageDeleted", new { chatGuid });
                Logger.Debug($"Broadcasted message deletion to audit room: {groupName}");
            }
            catch (Exception ex)
            {
                Logger.Error($"Error broadcasting audit message deletion: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Broadcast a file upload to all users viewing a specific question
        /// </summary>
        public async Task BroadcastFileUploaded(int checklistId, string questionGuid, string chatGuid, AuditCommunicationFileDto fileInfo)
        {
            try
            {
                var groupName = AuditCommunicationHub.GetGroupName(checklistId, questionGuid);
                await _hubContext.Clients.Group(groupName).SendAsync("receiveAuditFileUploaded", new { chatGuid, file = fileInfo });
                Logger.Debug($"Broadcasted file upload to audit room: {groupName}");
            }
            catch (Exception ex)
            {
                Logger.Error($"Error broadcasting audit file upload: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Broadcast file status change (approved/rejected) to all users viewing a specific question
        /// </summary>
        public async Task BroadcastFileStatusChanged(int checklistId, string questionGuid, string chatGuid, string fileGuid, string newStatus)
        {
            try
            {
                var groupName = AuditCommunicationHub.GetGroupName(checklistId, questionGuid);
                await _hubContext.Clients.Group(groupName).SendAsync("receiveAuditFileStatusChanged", new { chatGuid, fileGuid, status = newStatus });
                Logger.Debug($"Broadcasted file status change to audit room: {groupName}");
            }
            catch (Exception ex)
            {
                Logger.Error($"Error broadcasting audit file status change: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Broadcast a new communication started notification to the audit plan level
        /// </summary>
        public async Task BroadcastCommunicationStarted(int auditPlanId, int checklistId, string questionGuid, AuditCommunicationMessageDto message)
        {
            try
            {
                var groupName = AuditCommunicationHub.GetPlanGroupName(auditPlanId);
                await _hubContext.Clients.Group(groupName).SendAsync("receiveNewCommunication", new
                {
                    checklistId,
                    questionGuid,
                    message
                });
                Logger.Debug($"Broadcasted new communication to audit plan room: {groupName}");
            }
            catch (Exception ex)
            {
                Logger.Error($"Error broadcasting new communication: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Notify a specific user about a new message (for real-time notification)
        /// </summary>
        public async Task NotifyUser(long userId, AuditNotificationDto notification)
        {
            try
            {
                // User-specific group name
                var userGroupName = $"user_{userId}";
                await _hubContext.Clients.Group(userGroupName).SendAsync("receiveAuditNotification", notification);
                Logger.Debug($"Sent notification to user: {userId}");
            }
            catch (Exception ex)
            {
                Logger.Error($"Error sending notification to user {userId}: {ex.Message}", ex);
            }
        }
    }

    /// <summary>
    /// DTO for audit communication messages broadcast via SignalR
    /// </summary>
    public class AuditCommunicationMessageDto
    {
        public string ChatGuid { get; set; }
        public long? SenderId { get; set; }
        public string SenderName { get; set; }
        public string SenderRole { get; set; }
        public long? ReceiverId { get; set; }
        public string ReceiverName { get; set; }
        public string Message { get; set; }
        public DateTime CreatedDate { get; set; }
        public string QuestionGuid { get; set; }
        public string QuestionText { get; set; }
    }

    /// <summary>
    /// DTO for audit communication file info broadcast via SignalR
    /// </summary>
    public class AuditCommunicationFileDto
    {
        public string FileGuid { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileExtension { get; set; }
        public string ContentType { get; set; }
        public int FileSize { get; set; }
        public DateTime UploadedDate { get; set; }
        public string UploadedByName { get; set; }
    }

    /// <summary>
    /// DTO for audit notifications sent to specific users
    /// </summary>
    public class AuditNotificationDto
    {
        public string Type { get; set; } // "NewMessage", "FileUploaded", "FileApproved", "FileRejected"
        public int AuditPlanId { get; set; }
        public int ChecklistId { get; set; }
        public string QuestionGuid { get; set; }
        public string QuestionText { get; set; }
        public string SenderName { get; set; }
        public string Message { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
