using System;
using System.Collections.Generic;

namespace GRC.InternalAudit.Dtos
{
    // ============================================
    // DTOs for ByAudit ViewComponent New Tabs
    // ============================================

    #region Tab 3: Conversation Timeline DTOs

    /// <summary>
    /// Output for Conversation Timeline tab
    /// Shows department/process hierarchy with conversation threads
    /// </summary>
    public class ConversationTimelineOutput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public List<DepartmentConversationDto> Departments { get; set; }
        public QuestionConversationDetailDto ActiveQuestion { get; set; }
        public int TotalQuestions { get; set; }
        public int TotalConversations { get; set; }

        /// <summary>
        /// List of users available for @mentions (auditors and auditees)
        /// </summary>
        public List<MentionUserDto> MentionableUsers { get; set; }

        public ConversationTimelineOutput()
        {
            Departments = new List<DepartmentConversationDto>();
            MentionableUsers = new List<MentionUserDto>();
        }
    }

    /// <summary>
    /// User information for @mention functionality
    /// </summary>
    public class MentionUserDto
    {
        public long UserId { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; } // "Auditor" or "Auditee"
        public string Department { get; set; }
        public string ProfilePictureUrl { get; set; }
    }

    public class DepartmentConversationDto
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int PendingCount { get; set; }
        public string StatusBadge { get; set; } // "badge-pending", "badge-compliant"
        public List<ProcessConversationDto> Processes { get; set; }

        public DepartmentConversationDto()
        {
            Processes = new List<ProcessConversationDto>();
        }
    }

    public class ProcessConversationDto
    {
        public int ProcessId { get; set; }
        public string ProcessName { get; set; }
        public bool IsActive { get; set; }
        public List<QuestionConversationItemDto> Questions { get; set; }

        public ProcessConversationDto()
        {
            Questions = new List<QuestionConversationItemDto>();
        }
    }

    public class QuestionConversationItemDto
    {
        public string QuestionGuid { get; set; }
        public string QuestionText { get; set; }
        public string Status { get; set; } // "pending", "compliant", "noncompliant", "notstarted"
        public string StatusClass { get; set; } // "status-pending", "status-compliant"
        public bool IsActive { get; set; }
        public int MessageCount { get; set; }
    }

    public class QuestionConversationDetailDto
    {
        public string QuestionGuid { get; set; }
        public string QuestionText { get; set; }
        public string CurrentStatus { get; set; }
        public string StatusBadge { get; set; }
        public string AssignedTo { get; set; }
        public DateTime? LastUpdated { get; set; }
        public List<ConversationMessageDto> Messages { get; set; }

        public QuestionConversationDetailDto()
        {
            Messages = new List<ConversationMessageDto>();
        }
    }

    public class ConversationMessageDto
    {
        public string MessageId { get; set; }
        public string ChatGuid { get; set; } // Chat GUID for actions
        public string SenderName { get; set; }
        public string SenderRole { get; set; } // "Auditor", "Auditee"
        public string MessageClass { get; set; } // "auditor-message", "auditee-message"
        public string SenderClass { get; set; } // "auditor-sender", "auditee-sender"
        public string Message { get; set; }
        public DateTime SentDate { get; set; }
        public string TimeAgo { get; set; } // "Today, 10:45 AM"
        public List<AttachmentDto> Attachments { get; set; }

        // Recipient/Addressee information
        public string RecipientName { get; set; } // Assigned person or auditee name
        public string RecipientDepartment { get; set; } // Department name in parentheses

        // Permission flags for role-based UI
        public bool CanResolve { get; set; } // Can approve/reject (for auditors on auditee evidence)
        public bool CanReply { get; set; } // Can reply to this conversation
        public bool CanUploadEvidence { get; set; } // Can upload evidence attachments
        public bool CanApproveEvidence { get; set; } // Can approve evidence (auditor only)
        public bool CanRejectEvidence { get; set; } // Can reject evidence (auditor only)
        public bool CanDelete { get; set; } // Can delete message (sender only)

        // Sender identification for delete permission check
        public long? SenderId { get; set; }

        public ConversationMessageDto()
        {
            Attachments = new List<AttachmentDto>();
        }
    }

    public class AttachmentDto
    {
        public string FileGuid { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; } // Blob path for download/view
        public string FileIcon { get; set; } // "fa-file-pdf", "fa-file-word"
    }

    #endregion

    #region Tab 4: Compliance Matrix DTOs

    /// <summary>
    /// Output for Compliance Matrix tab
    /// Shows summary statistics and detailed matrix table
    /// </summary>
    public class ComplianceMatrixOutput
    {
        public MatrixSummaryDto Summary { get; set; }
        public List<MatrixRowDto> Rows { get; set; }
        public int ChecklistType { get; set; } // 1 = Clause-based, 2 = Process-based

        public ComplianceMatrixOutput()
        {
            Summary = new MatrixSummaryDto();
            Rows = new List<MatrixRowDto>();
        }
    }

    public class MatrixSummaryDto
    {
        public int TotalQuestions { get; set; }
        public int CompliantCount { get; set; }
        public int NonCompliantCount { get; set; }
        public int PendingCount { get; set; }
        public int CompliantPercent { get; set; }
        public int ProcessCount { get; set; } // Number of unique processes
    }

    public class MatrixRowDto
    {
        public string Department { get; set; }
        public string Process { get; set; }
        public string QuestionGuid { get; set; }
        public string QuestionText { get; set; }
        public string Status { get; set; } // "Compliant", "Non-Compliant", "In Discussion"
        public string StatusBadge { get; set; } // "badge-compliant", "badge-noncompliant", "badge-pending"
        public string AskedDate { get; set; }
        public string LastResponseDate { get; set; }
        public bool EvidenceProvided { get; set; }
        public int EvidenceCount { get; set; }
        public bool IsResolved { get; set; }
    }

    #endregion

    #region Tab 5: Kanban Board DTOs

    /// <summary>
    /// Output for Kanban Board tab
    /// Shows questions organized by status columns
    /// </summary>
    public class KanbanDataOutput
    {
        public List<KanbanColumnDto> Columns { get; set; }

        public KanbanDataOutput()
        {
            Columns = new List<KanbanColumnDto>();
        }
    }

    public class KanbanColumnDto
    {
        public string ColumnId { get; set; } // "to-answer", "in-discussion", "compliant", "non-compliant"
        public string ColumnTitle { get; set; }
        public int CardCount { get; set; }
        public List<KanbanCardDto> Cards { get; set; }

        public KanbanColumnDto()
        {
            Cards = new List<KanbanCardDto>();
        }
    }

    public class KanbanCardDto
    {
        public string QuestionGuid { get; set; }
        public string QuestionId { get; set; } // Display ID like "Q3.1"
        public string QuestionText { get; set; }
        public string Department { get; set; }
        public string Process { get; set; }
        public List<UserAvatarDto> Participants { get; set; }

        public KanbanCardDto()
        {
            Participants = new List<UserAvatarDto>();
        }
    }

    public class UserAvatarDto
    {
        public string UserName { get; set; }
        public string Initials { get; set; }
        public string AvatarClass { get; set; } // "avatar-auditor", "avatar-auditee"
    }

    #endregion

    #region Tab 6: Analytics & Charts DTOs

    /// <summary>
    /// Output for Analytics & Charts tab
    /// Provides data for visualization (charts and metrics)
    /// </summary>
    public class AuditAnalyticsOutput
    {
        public ComplianceOverviewChartData ComplianceOverview { get; set; }
        public List<DepartmentComplianceData> DepartmentComparison { get; set; }
        public ConversationTrendsData ConversationTrends { get; set; }
        public List<MetricCardData> Metrics { get; set; }

        public AuditAnalyticsOutput()
        {
            ComplianceOverview = new ComplianceOverviewChartData();
            DepartmentComparison = new List<DepartmentComplianceData>();
            ConversationTrends = new ConversationTrendsData();
            Metrics = new List<MetricCardData>();
        }
    }

    public class ComplianceOverviewChartData
    {
        public int Compliant { get; set; }
        public int NonCompliant { get; set; }
        public int InDiscussion { get; set; }
        public int NotStarted { get; set; }
    }

    public class DepartmentComplianceData
    {
        public string Department { get; set; }
        public int CompliantCount { get; set; }
        public int NonCompliantCount { get; set; }
        public int PendingCount { get; set; }
    }

    public class ConversationTrendsData
    {
        public List<string> Dates { get; set; } // ["Dec 1", "Dec 2", ...]
        public List<int> MessageCounts { get; set; } // [5, 8, 12, ...]

        public ConversationTrendsData()
        {
            Dates = new List<string>();
            MessageCounts = new List<int>();
        }
    }

    public class MetricCardData
    {
        public string MetricName { get; set; }
        public string MetricValue { get; set; }
        public string MetricLabel { get; set; }
        public string TrendDirection { get; set; } // "up", "down", "neutral"
        public string TrendClass { get; set; } // "trend-up", "trend-down"
        public string TrendText { get; set; } // "+15% from last week"
    }

    #endregion

    #region Input DTOs

    public class GetConversationTimelineInput
    {
        public int AuditPlanId { get; set; }
        public int ChecklistType { get; set; } // 1=Clause, 2=Process
        public string ActiveQuestionGuid { get; set; } // Optional - to highlight specific question
    }

    public class GetComplianceMatrixInput
    {
        public int AuditPlanId { get; set; }
        public int ChecklistType { get; set; }
    }

    public class GetKanbanDataInput
    {
        public int AuditPlanId { get; set; }
        public int ChecklistType { get; set; }
    }

    public class GetAuditAnalyticsInput
    {
        public int AuditPlanId { get; set; }
        public int ChecklistType { get; set; }
    }

    #endregion
}
