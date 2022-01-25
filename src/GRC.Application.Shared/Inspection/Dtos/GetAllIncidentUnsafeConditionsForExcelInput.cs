using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentUnsafeConditionsForExcelInput
    {
		public string Filter { get; set; }

		public string NameFilter { get; set; }



    }
}