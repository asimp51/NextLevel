using System.Collections.Generic;
using Abp.Application.Services.Dto;
using GRC.Editions.Dto;

namespace GRC.MultiTenancy.Dto
{
    public class GetTenantFeaturesEditOutput
    {
        public List<NameValueDto> FeatureValues { get; set; }

        public List<FlatFeatureDto> Features { get; set; }
    }
}