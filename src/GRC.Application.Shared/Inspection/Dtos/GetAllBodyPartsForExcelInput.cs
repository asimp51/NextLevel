using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllBodyPartsForExcelInput
    {
		public string Filter { get; set; }

		public string BodyNameFilter { get; set; }



    }
}