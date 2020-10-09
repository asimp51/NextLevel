using Abp.Application.Services.Dto;
using System;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllChecklistSubClausesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string SubClauseFilter { get; set; }

		public int? MaxChecklistMasterIdFilter { get; set; }
		public int? MinChecklistMasterIdFilter { get; set; }



    }
}