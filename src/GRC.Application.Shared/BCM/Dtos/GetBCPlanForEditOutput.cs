using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class GetBCPlanForEditOutput
    {
        public CreateOrEditBCPlanDto BCPlan { get; set; }

        public string TblTeamTeamName { get; set; }

        public string BCRevoveryStrategyTitle { get; set; }

        public string BIProcessTitle { get; set; }

    }
}