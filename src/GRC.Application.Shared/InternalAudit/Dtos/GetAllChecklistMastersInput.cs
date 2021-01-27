using Abp.Application.Services.Dto;
using System;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllChecklistMastersInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string MainClauseTitleFilter { get; set; }

		public int? MaxManagementSystemTypeIdFilter { get; set; }
		public int? MinManagementSystemTypeIdFilter { get; set; }

		public int? MaxChecklistDetailIdFilter { get; set; }
		public int? MinChecklistDetailIdFilter { get; set; }



    }
}