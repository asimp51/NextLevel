using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllManagementSystemTypesForExcelInput
    {
		public string Filter { get; set; }

		public string ManagementSystemNameFilter { get; set; }

		public string ManagementSystemShortNameFilter { get; set; }



    }
}