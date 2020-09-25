using System.Threading.Tasks;
using Abp.Application.Services;
using GRC.MultiTenancy.Payments.PayPal.Dto;

namespace GRC.MultiTenancy.Payments.PayPal
{
    public interface IPayPalPaymentAppService : IApplicationService
    {
        Task ConfirmPayment(long paymentId, string paypalOrderId);

        PayPalConfigurationDto GetConfiguration();
    }
}
