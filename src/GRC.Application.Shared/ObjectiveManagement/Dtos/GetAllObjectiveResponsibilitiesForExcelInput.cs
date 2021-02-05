using Abp.Application.Services.Dto;
using System;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetAllObjectiveResponsibilitiesForExcelInput
    {
		public string Filter { get; set; }


		 public string ObjectiveDescriptionFilter { get; set; }

		 		 public string UserNameFilter { get; set; }

		 
    }
}