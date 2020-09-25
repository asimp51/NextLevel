using System.Threading.Tasks;
using Abp.Application.Services;

namespace GRC.MultiTenancy
{
    public interface ISubscriptionAppService : IApplicationService
    {
        Task DisableRecurringPayments();

        Task EnableRecurringPayments();
    }
}
