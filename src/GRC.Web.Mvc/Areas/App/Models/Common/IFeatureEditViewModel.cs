using System.Collections.Generic;
using Abp.Application.Services.Dto;
using GRC.Editions.Dto;

namespace GRC.Web.Areas.App.Models.Common
{
    public interface IFeatureEditViewModel
    {
        List<NameValueDto> FeatureValues { get; set; }

        List<FlatFeatureDto> Features { get; set; }
    }
}