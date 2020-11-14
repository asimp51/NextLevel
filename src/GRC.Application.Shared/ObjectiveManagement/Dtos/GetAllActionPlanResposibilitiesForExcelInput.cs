using Abp.Application.Services.Dto;
using System;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetAllActionPlanResposibilitiesForExcelInput
    {
		public string Filter { get; set; }

		public int? MaxActionPlanIdFilter { get; set; }
		public int? MinActionPlanIdFilter { get; set; }

		public long? MaxUserIdFilter { get; set; }
		public long? MinUserIdFilter { get; set; }



    }
}