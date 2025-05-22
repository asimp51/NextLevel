using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Mail;
using Abp;
using DevExpress.XtraPrinting;
using GRC.CAR.Dtos;
using GRC.InternalAudit.Dtos;
using GRC.MRM.Dtos;
using GRC.WorkManagement.Dtos;

namespace GRC.Authorization.Users.Dto
{
    public class ImportUsersFromExcelJobArgs
    {
        public int? TenantId { get; set; }

        public Guid BinaryObjectId { get; set; }

        public UserIdentifier User { get; set; }
    }

    public class EmailNotificationJobArgs
    {
        public int? TenantId { get; set; }
        public int? Id { get; set; }

        public List<long> UserIds { get; set; }
        public MailMessage mMessage { get; set; }
        public Attachment Attachment { get; set; }
        public long? UserId { get; set; }
        public string Template { get; set; }
        public string Type { get; set; }
        public string Body { get; set; }
        public PrintingSystemBase printingSystemWithEditingFields { get; set; }
        public CreateOrEditManagementReviewDto ManagementReview { get; set; }
        public GetInternalAuditScheduleForViewDto AuditPlan { get; set; }
        public byte[] attachmentData { get; set; }
        public string fileName { get; set; }
        public string mimeType { get; set; }
    }


    public class TaskNotificationJobArgs
    {
        public int? TenantId { get; set; }

        public List<long> UserIds { get; set; }

        public int? NotificationType { get; set; }

        public long? UserId { get; set; }
        public long? SenderId { get; set; }
        public string HostEmail { get; set; }

        public CreateOrEditTodolistDto1 Task { get; set; }
        public CreateProjectFileDto DocumentApproval { get; set; }
        public EditProjectFileDto Approval { get; set; }
        public CreateOrEditProjectFileWorkflowDto WorkFlowApproval { get; set; }


    }

    public class RiskTypeSeedingJobArgs
    {
        public int? TenantId { get; set; }

        public long? OrganizationUnitId { get; set; }
        public UserIdentifier User { get; set; }
        public long? UserId { get; set; }


    }
    public class CANotificationJobArgs
    {
        public int? TenantId { get; set; }

        public List<long> UserIds { get; set; }

        public int? NotificationType { get; set; }

        public long? UserId { get; set; }
        public long? SenderId { get; set; }
        public string HostEmail { get; set; }

        public CreateOrEditCorrectiveActionDto Corrective { get; set; }
        public CreateProjectFileDto DocumentApproval { get; set; }
        public EditProjectFileDto Approval { get; set; }
        public CreateOrEditProjectFileWorkflowDto WorkFlowApproval { get; set; }



    }

}
