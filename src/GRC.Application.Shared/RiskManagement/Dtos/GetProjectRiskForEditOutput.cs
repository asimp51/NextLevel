using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetProjectRiskForEditOutput
    {
        public CreateOrEditProjectRiskDto ProjectRisk { get; set; }

        public string ProjectSubTypeTitle { get; set; }

    }
}