using Abp.Application.Services.Dto;
using System;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetAllCorporateObjectivesForExcelInput
    {
		public string Filter { get; set; }

		public string ObjectiveFilter { get; set; }



    }
}