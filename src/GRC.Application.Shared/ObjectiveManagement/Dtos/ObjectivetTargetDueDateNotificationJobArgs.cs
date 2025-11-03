using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.ObjectiveManagement.Dtos
{
    public class ObjectivetTargetDueDateNotificationJobArgs
    {
        public int? TenantId { get; set; }

        public List<long> UserIds { get; set; }

        public int? NotificationType { get; set; }

        public long? UserId { get; set; }
        public long? SenderId { get; set; }
        public string HostEmail { get; set; }
      
        public GetObjectiveViewDto Objectives { get; set; }
    }
}
