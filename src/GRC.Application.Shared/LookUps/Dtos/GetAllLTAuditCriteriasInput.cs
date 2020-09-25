using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllLTAuditCriteriasInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string AuditCriteriaNameFilter { get; set; }

		public int? MaxLTAuditTypeIdFilter { get; set; }
		public int? MinLTAuditTypeIdFilter { get; set; }


		 public string LTAuditTypeAuditTypeNameFilter { get; set; }

		 
    }
}