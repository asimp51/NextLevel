using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetAllTblHSEEnvironmentalImpactsForExcelInput
    {
		public string Filter { get; set; }

		public string EnvironmentalImpactNameFilter { get; set; }



    }
}