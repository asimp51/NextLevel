using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.RiskManagement.Dtos
{
    public class GetRiskHazardForEditOutput
    {
		public CreateOrEditRiskHazardDto RiskHazard { get; set; }
		public RiskHazardDto RiskHazardReport { get; set; }

        public List<RiskTypeExampleDto> RiskTypeExample { get; set; }
        public List<ProjectRiskDto> ProjectRisk { get; set; }


        public List<CreateOrEditRiskHazardDto> RiskHazards { get; set; }
		public List<CreateOrEditRiskMitigationDto> RiskMitigation { get; set; }

		public string RiskImpactTitle { get; set;}

		public string RiskTypeTitle { get; set;}

		public string RiskActivityActivity { get; set;}

	}
}