using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class GetAllDocumentActivitiesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string ActivityFilter { get; set; }

		public string ResponsibilityNameFilter { get; set; }

		public string RecordsFilter { get; set; }

		public string ControlsFilter { get; set; }

		public string FilePathFilter { get; set; }

		public string SubSectionNoFilter { get; set; }


		 public string DocumentProcessProcessNameFilter { get; set; }

		 		 public string LTDesignationDesignationTitleFilter { get; set; }

		 
    }
}