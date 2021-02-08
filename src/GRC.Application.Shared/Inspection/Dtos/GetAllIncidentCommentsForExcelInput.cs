using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentCommentsForExcelInput
    {
		public string Filter { get; set; }

		public string CommentsFilter { get; set; }


		 public string IncidentIncidentNameFilter { get; set; }

		 
    }
}