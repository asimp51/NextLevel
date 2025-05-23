using System;
using System.Collections.Generic;
using System.Text;
using GRC.WorkManagement.Dtos;

namespace GRC.CAR.Dtos
{
    public class CANotificationJobArgs
    {
        public int? TenantId { get; set; }

        public List<long> UserIds { get; set; }

        public int? NotificationType { get; set; }

        public long? UserId { get; set; }
        public long? SenderId { get; set; }
        public string HostEmail { get; set; }
        public int? Status { get; set; }
        public CreateOrEditCorrectiveActionDto Corrective { get; set; }
        


    }
}
