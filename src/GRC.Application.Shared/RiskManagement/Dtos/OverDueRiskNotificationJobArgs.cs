using GRC.InternalAudit.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.RiskManagement.Dtos
{
    public class OverDueRiskNotificationJobArgs
    {
        public int? TenantId { get; set; }

        public List<long> UserIds { get; set; }

        public int? NotificationType { get; set; }

        public long? UserId { get; set; }
        public long? SenderId { get; set; }
        public string HostEmail { get; set; }
        public int DaysBeforeDue { get; set; }
        public string RiskType { get; set; }
        public RiskDto Risk { get; set; }
    }
}
