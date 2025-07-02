using GRC.MRM.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.Authorization.Users.Dto
{
    public class OverDueTaskNotificationJobArgs
    {
        public int? TenantId { get; set; }

        public List<long> UserIds { get; set; }

        public int? NotificationType { get; set; }

        public long? UserId { get; set; }
        public long? SenderId { get; set; }
        public string HostEmail { get; set; }
        public string Tommorow { get; set; }

        public CreateOrEditTodolistDto1 Task { get; set; }
    }
}
