using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetLikelihoodForEditOutput
    {
		public CreateOrEditLikelihoodDto Likelihood { get; set; }


    }
}