using System.Threading.Tasks;
using Abp.Application.Services;
using GRC.MultiTenancy.Payments.Dto;
using GRC.MultiTenancy.Payments.Stripe.Dto;

namespace GRC.MultiTenancy.Payments.Stripe
{
    public interface IStripePaymentAppService : IApplicationService
    {
        Task ConfirmPayment(StripeConfirmPaymentInput input);

        StripeConfigurationDto GetConfiguration();

        Task<SubscriptionPaymentDto> GetPaymentAsync(StripeGetPaymentInput input);

        Task<string> CreatePaymentSession(StripeCreatePaymentSessionInput input);
    }
}