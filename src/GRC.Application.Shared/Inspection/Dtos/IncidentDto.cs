
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentDto : EntityDto
    {
		public int Priority { get; set; }

		public int Status { get; set; }

		public DateTime DueDate { get; set; }

		public string IncidentName { get; set; }

		public string IncidentDescription { get; set; }


		 public long Assignee { get; set; }

		 		 public int IncidentCategoryId { get; set; }

		 
    }
}