using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Abp.Notifications;

namespace GRC.Notifications.Dto
{
    public class GetNotificationsOutput : PagedResultDto<UserNotification>
    {
        public int UnreadCount { get; set; }
        public List<long> CreatorUserId { get; set; }

        public GetNotificationsOutput(int totalCount, int unreadCount, List<UserNotification> notifications, List<long> creatorUserId)
            :base(totalCount, notifications)
        {
            UnreadCount = unreadCount;
            CreatorUserId = creatorUserId;
        }
    }
}