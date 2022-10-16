
using System;
using Abp.Application.Services.Dto;

namespace GRC.WorkManagement.Dtos
{
    public class ProjectDto : AuditedEntityDto
    {
		public string Name { get; set; }
		public  int? ParentId { get; set; }
		public  string Code { get; set; }
		public string Description { get; set; }

		public int? AccessType { get; set; }
		public int? Type { get; set; }
		public virtual DateTime? Completiondate { get; set; }
		public virtual int? Duration { get; set; }


		public virtual int? Progress { get; set; }
		public virtual int? Priority { get; set; }

		public virtual int? Status { get; set; }

		public virtual bool IsCompleted { get; set; }
		public string Icon { get; set; }

		public string Color { get; set; }

		public DateTime? Startdate { get; set; }

		public DateTime? Enddate { get; set; }



    }
}