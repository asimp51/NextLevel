using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentEstimatorsForExcelInput
    {
		public string Filter { get; set; }

		public string DescriptionFilter { get; set; }



    }
}