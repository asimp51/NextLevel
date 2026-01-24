using GRC.Common.Dtos;
using System;
using System.Collections.Generic;

namespace GRC.Common.Dtos
{
    /// <summary>
    /// Background job arguments for sending application reminder notifications
    /// </summary>
    public class ApplicationReminderNotificationJobArgs
    {
        public int? TenantId { get; set; }

        /// <summary>
        /// The reminder ID
        /// </summary>
        public int ReminderId { get; set; }

        /// <summary>
        /// User ID for individual reminder (when IsSingle = 1)
        /// </summary>
        public long? UserId { get; set; }

        /// <summary>
        /// Team ID for team reminder (when IsSingle = 0)
        /// </summary>
        public int? TeamId { get; set; }

        /// <summary>
        /// List of user IDs to send notification to (populated from team members)
        /// </summary>
        public List<long> UserIds { get; set; }

        /// <summary>
        /// External email address for non-user recipients
        /// </summary>
        public string ExternalEmail { get; set; }

        /// <summary>
        /// The reminder message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// The reminder date
        /// </summary>
        public DateTime ReminderDate { get; set; }

        /// <summary>
        /// The record ID this reminder is associated with
        /// </summary>
        public int? RecordId { get; set; }

        /// <summary>
        /// The module ID this reminder is associated with
        /// </summary>
        public int? ModuleId { get; set; }

        /// <summary>
        /// 1 = Individual, 0 = Team
        /// </summary>
        public int? IsSingle { get; set; }

        /// <summary>
        /// The sender's user ID
        /// </summary>
        public long? SenderId { get; set; }
    }
}
