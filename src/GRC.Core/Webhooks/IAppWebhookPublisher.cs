using System.Threading.Tasks;
using GRC.Authorization.Users;

namespace GRC.WebHooks
{
    public interface IAppWebhookPublisher
    {
        Task PublishTestWebhook();
    }
}
