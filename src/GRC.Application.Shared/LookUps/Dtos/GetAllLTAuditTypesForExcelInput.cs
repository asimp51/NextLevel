using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllLTAuditTypesForExcelInput
    {
		public string Filter { get; set; }

		public string AuditTypeNameFilter { get; set; }



    }
}