using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.Audit.Dtos
{
    public class GetAllTblQMSAuditCriteriasInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string AuditCriteriaNameFilter { get; set; }


		 public string LTAuditTypeAuditTypeNameFilter { get; set; }

		 
    }
}