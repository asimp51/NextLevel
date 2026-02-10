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
    public interface IChatCommunicator
    {
        Task SendMessageToClient(IReadOnlyList<IOnlineClient> clients, ChatMessage message);
        Task SendMessageToAll(IReadOnlyList<IOnlineClient> clients, GetApplicationCommentsForViewDto message);
        Task UpdateApproverCount(IReadOnlyList<IOnlineClient> clients, ApprovalDetails message);
        Task SendFriendshipRequestToClient(IReadOnlyList<IOnlineClient> clients, Friendship friend, bool isOwnRequest, bool isFriendOnline);

        Task SendUserConnectionChangeToClients(IReadOnlyList<IOnlineClient> clients, UserIdentifier user, bool isConnected);

        Task SendUserStateChangeToClients(IReadOnlyList<IOnlineClient> clients, UserIdentifier user, FriendshipState newState);

        Task SendAllUnreadMessagesOfUserReadToClients(IReadOnlyList<IOnlineClient> clients, UserIdentifier user);

        Task SendReadStateChangeToClients(IReadOnlyList<IOnlineClient> onlineFriendClients, UserIdentifier user);

        /// <summary>
        /// Send audit communication message to clients for real-time updates
        /// </summary>
        Task SendAuditCommunication(IReadOnlyList<IOnlineClient> clients, AuditCommunicationMessageDto message);

        /// <summary>
        /// Send NC (Non-Conformity) communication message to clients for real-time updates
        /// </summary>
        Task SendNcCommunication(IReadOnlyList<IOnlineClient> clients, NcCommunicationMessageDto message);

        /// <summary>
        /// Broadcast KPI value update to all connected clients
        /// </summary>
        Task SendKPIUpdate(int kpiId, object kpiData);

        /// <summary>
        /// Broadcast KPI alert (threshold breach, target change) to all connected clients
        /// </summary>
        Task SendKPIAlert(int kpiId, string alertType, string message);

        /// <summary>
        /// Broadcast organization-level KPI update to all connected clients
        /// </summary>
        Task SendOrganizationKPIUpdate(long organizationUnitId, object kpiData);

        /// <summary>
        /// Broadcast KPI dashboard update (calculation progress) to all connected clients
        /// </summary>
        Task SendKPIDashboardUpdate(object dashboardData);
    }

    /// <summary>
    /// DTO for real-time audit communication messages
    /// </summary>
    public class AuditCommunicationMessageDto
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public string QuestionGuid { get; set; }
        public string ChatGuid { get; set; }
        public string Message { get; set; }
        public long SenderId { get; set; }
        public string SenderName { get; set; }
        public string SenderRole { get; set; } // "Auditor" or "Auditee"
        public string TimeAgo { get; set; }
        public System.DateTime SentDate { get; set; }
        public List<AuditCommunicationAttachmentDto> Attachments { get; set; }

        /// <summary>
        /// Whether the recipient can approve evidence (only true for Auditors receiving Auditee messages with attachments)
        /// </summary>
        public bool CanApproveEvidence { get; set; }

        /// <summary>
        /// Whether the recipient can reject evidence (only true for Auditors receiving Auditee messages with attachments)
        /// </summary>
        public bool CanRejectEvidence { get; set; }

        /// <summary>
        /// Whether the message has file attachments
        /// </summary>
        public bool HasAttachments { get; set; }

        /// <summary>
        /// Whether this is a delete notification (message was soft-deleted by sender)
        /// </summary>
        public bool IsDeleted { get; set; }
    }

    /// <summary>
    /// DTO for audit communication attachments
    /// </summary>
    public class AuditCommunicationAttachmentDto
    {
        public string FileGuid { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileIcon { get; set; }
    }

    /// <summary>
    /// DTO for real-time NC (Non-Conformity) communication messages
    /// </summary>
    public class NcCommunicationMessageDto
    {
        public int InspectionId { get; set; }
        public string NcId { get; set; }
        public string MessageId { get; set; }
        public string Message { get; set; }
        public long? UserId { get; set; }
        public string UserName { get; set; }
        public bool IsExternal { get; set; }
        public System.DateTime Timestamp { get; set; }
        public string TimeAgo { get; set; }
        public List<string> AttachmentIds { get; set; }

        /// <summary>
        /// Action type: "add", "delete"
        /// </summary>
        public string Action { get; set; }
    }
}
