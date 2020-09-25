using System.Collections.Generic;
using GRC.Editions.Dto;
using GRC.MultiTenancy.Payments;

namespace GRC.Web.Models.Payment
{
    public class ExtendEditionViewModel
    {
        public EditionSelectDto Edition { get; set; }

        public List<PaymentGatewayModel> PaymentGateways { get; set; }
    }
}