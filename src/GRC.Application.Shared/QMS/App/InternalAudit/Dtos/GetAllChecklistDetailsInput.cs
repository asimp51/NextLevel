using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.App.InternalAudit.Dtos
{
    public class GetAllChecklistDetailsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string ChecklistNameFilter { get; set; }

		public string DescriptionFilter { get; set; }



    }
}