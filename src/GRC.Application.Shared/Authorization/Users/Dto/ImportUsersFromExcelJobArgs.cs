using System;
using System.Collections.Generic;
using Abp;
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

        public List<long> UserIds { get; set; }

        public long? UserId { get; set; }
        public string Template { get; set; }


        public CreateOrEditManagementReviewDto ManagementReview { get; set; }
        public GetInternalAuditScheduleForViewDto AuditPlan { get; set; }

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

}
