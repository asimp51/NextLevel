using Abp.Application.Services.Dto;
using System;

namespace GRC.RiskManagement.Dtos
{
    public class GetAllHazardResponsibilitiesForExcelInput
    {
		public string Filter { get; set; }


		 public string RiskHazardDescriptionFilter { get; set; }

		 		 public string UserNameFilter { get; set; }

		 
    }
}