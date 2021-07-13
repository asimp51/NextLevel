using Abp.Application.Services.Dto;
using System;

namespace GRC.Risk.Dtos
{
    public class GetAllConsequencesForExcelInput
    {
		public string Filter { get; set; }

		public string NameFilter { get; set; }

		public string DescriptionFilter { get; set; }



    }
}