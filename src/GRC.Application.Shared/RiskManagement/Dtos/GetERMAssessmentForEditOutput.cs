using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetERMAssessmentForEditOutput
    {
        public CreateOrEditERMAssessmentDto ERMAssessment { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

    }
}