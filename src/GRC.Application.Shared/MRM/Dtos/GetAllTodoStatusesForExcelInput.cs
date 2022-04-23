using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllTodoStatusesForExcelInput
    {
		public string Filter { get; set; }

		public string NameFilter { get; set; }

		public string ColorFilter { get; set; }

		public string IconFilter { get; set; }



    }
}