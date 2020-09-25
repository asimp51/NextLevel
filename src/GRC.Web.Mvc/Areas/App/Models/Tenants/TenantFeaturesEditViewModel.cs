using Abp.AutoMapper;
using GRC.MultiTenancy;
using GRC.MultiTenancy.Dto;
using GRC.Web.Areas.App.Models.Common;

namespace GRC.Web.Areas.App.Models.Tenants
{
    [AutoMapFrom(typeof (GetTenantFeaturesEditOutput))]
    public class TenantFeaturesEditViewModel : GetTenantFeaturesEditOutput, IFeatureEditViewModel
    {
        public Tenant Tenant { get; set; }
    }
}