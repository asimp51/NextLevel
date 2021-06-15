using Abp.Application.Services.Dto;
using System;

namespace GRC.Improvement.Dtos
{
    public class GetAllProjectSubTypesForExcelInput
    {
		public string Filter { get; set; }

		public string NameFilter { get; set; }


		 public string ProjectTypeNameFilter { get; set; }

		 
    }
}