using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.Audit.Dtos
{
    public class GetAllTblQMSAuditTypesForExcelInput
    {
		public string Filter { get; set; }

		public string AuditTypeNameFilter { get; set; }



    }
}