using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllTaskPrioritiesForExcelInput
    {
		public string Filter { get; set; }

		public string PriorityNameFilter { get; set; }

		public string ColorFilter { get; set; }



    }
}