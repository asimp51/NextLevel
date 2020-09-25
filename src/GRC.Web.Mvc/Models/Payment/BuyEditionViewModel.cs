using System.Collections.Generic;
using GRC.Editions;
using GRC.Editions.Dto;
using GRC.MultiTenancy.Payments;
using GRC.MultiTenancy.Payments.Dto;

namespace GRC.Web.Models.Payment
{
    public class BuyEditionViewModel
    {
        public SubscriptionStartType? SubscriptionStartType { get; set; }

        public EditionSelectDto Edition { get; set; }

        public decimal? AdditionalPrice { get; set; }

        public EditionPaymentType EditionPaymentType { get; set; }

        public List<PaymentGatewayModel> PaymentGateways { get; set; }
    }
}
