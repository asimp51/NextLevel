using System.Threading.Tasks;
using Abp.Webhooks;

namespace GRC.WebHooks
{
    public interface IWebhookEventAppService
    {
        Task<WebhookEvent> Get(string id);
    }
}
