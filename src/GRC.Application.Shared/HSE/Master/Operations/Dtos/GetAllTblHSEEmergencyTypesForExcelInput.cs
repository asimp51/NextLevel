using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEEmergencyTypesForExcelInput
    {
		public string Filter { get; set; }

		public string EmergencyTypeNameFilter { get; set; }



    }
}