using System.Collections.Generic;
using System.Threading.Tasks;
using Abp;
using Abp.RealTime;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.Friendships;
using GRC.WorkManagement.Dtos;

namespace GRC.Chat
{
    public interface IChatCommunicator
    {
        Task SendMessageToClient(IReadOnlyList<IOnlineClient> clients, ChatMessage message);
        Task SendMessageToAll(IReadOnlyList<IOnlineClient> clients, GetApplicationCommentsForViewDto message);
        Task UpdateApproverCount(IReadOnlyList<IOnlineClient> clients, ApprovalDetails message);
        Task SendFriendshipRequestToClient(IReadOnlyList<IOnlineClient> clients, Friendship friend, bool isOwnRequest, bool isFriendOnline);

        Task SendUserConnectionChangeToClients(IReadOnlyList<IOnlineClient> clients, UserIdentifier user, bool isConnected);

        Task SendUserStateChangeToClients(IReadOnlyList<IOnlineClient> clients, UserIdentifier user, FriendshipState newState);

        Task SendAllUnreadMessagesOfUserReadToClients(IReadOnlyList<IOnlineClient> clients, UserIdentifier user);

        Task SendReadStateChangeToClients(IReadOnlyList<IOnlineClient> onlineFriendClients, UserIdentifier user);
    }
}
