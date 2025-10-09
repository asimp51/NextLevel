using GRC.InternalAudit.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.Inspection.Dtos
{
    public class InitiatedIncidentNotificationJobArgs
    {
        public int? TenantId { get; set; }

        public List<long> UserIds { get; set; }

        public int? NotificationType { get; set; }

        public long? UserId { get; set; }
        public long? SenderId { get; set; }
        public string HostEmail { get; set; }
        public string IncidentType { get; set; }        
        public IncidentDto Incident { get; set; }
        
    }
}
