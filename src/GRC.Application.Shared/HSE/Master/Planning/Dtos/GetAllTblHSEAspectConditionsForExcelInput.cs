using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetAllTblHSEAspectConditionsForExcelInput
    {
		public string Filter { get; set; }

		public string AspectConditionNameFilter { get; set; }



    }
}