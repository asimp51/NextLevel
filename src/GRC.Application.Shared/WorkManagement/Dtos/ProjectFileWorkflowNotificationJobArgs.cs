using GRC.Inspection.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.WorkManagement.Dtos
{
    public class ProjectFileWorkflowNotificationJobArgs
    {
        /// <summary>
        /// Notification Type Constants
        /// </summary>
        public const int DocumentManagementOverdue = 1;
        public const int NeedApproval = 2;
        public const int RemovedFromApproval = 3;

        public int? TenantId { get; set; }

        public List<long> UserIds { get; set; }

        public int? NotificationType { get; set; }

        public long? UserId { get; set; }
        public long? SenderId { get; set; }
        public string HostEmail { get; set; }
        public GetProjectFileWorkflowViewDto ProjectFileWorkFlow { get; set; }
    }
}
