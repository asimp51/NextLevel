using GRC.Editions;
using GRC.Editions.Dto;
using GRC.MultiTenancy.Payments;
using GRC.Security;
using GRC.MultiTenancy.Payments.Dto;

namespace GRC.Web.Models.TenantRegistration
{
    public class TenantRegisterViewModel
    {
        public PasswordComplexitySetting PasswordComplexitySetting { get; set; }

        public int? EditionId { get; set; }

        public SubscriptionStartType? SubscriptionStartType { get; set; }

        public EditionSelectDto Edition { get; set; }

        public EditionPaymentType EditionPaymentType { get; set; }
    }
}
