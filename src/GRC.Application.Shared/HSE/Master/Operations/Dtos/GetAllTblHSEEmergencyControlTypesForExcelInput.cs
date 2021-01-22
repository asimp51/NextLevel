using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEEmergencyControlTypesForExcelInput
    {
		public string Filter { get; set; }

		public string EmergencyControlTypeNameFilter { get; set; }



    }
}