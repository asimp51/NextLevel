using GRC.InternalAudit.Dtos;
using System;

namespace GRC.MultiTenancy.Dto
{
    public class OverDueTanentSubscriptionNotificationJobArgs
    {
        public int? TenantId { get; set; }

        public int? NotificationType { get; set; }

        public long? UserId { get; set; }
        public long? SenderId { get; set; }
        public string HostEmail { get; set; }

        public TenantDto1 Tenants { get; set; }
        public string ExpiryMonth { get; set; }
        public string Days { get; set; }
    }
}
