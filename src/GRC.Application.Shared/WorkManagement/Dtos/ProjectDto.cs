
using System;
using Abp.Application.Services.Dto;

namespace GRC.WorkManagement.Dtos
{
    public class ProjectDto : AuditedEntityDto
    {
		public string Name { get; set; }
        public long? OrganizationUnitId { get; set; }

        public string Description { get; set; }
		public int? AccessType { get; set; }

		public int? ParentId { get; set; }
		public  string Code { get; set; }
        public int TaskCount { get; set; }

        public int? Type { get; set; }
		public  DateTime? Completiondate { get; set; }
		public  decimal? Duration { get; set; }

		public int? RowNo { get; set; }
		public string Level { get; set; }
        public string Predecessor { get; set; }

        public int? Progress { get; set; }
		public  int? Priority { get; set; }

		public  int? Status { get; set; }
		public string PriorityName { get; set; }
		public string Hierarchy { get; set; }

		public string StatusName { get; set; }
		public  bool IsCompleted { get; set; }
		public string Icon { get; set; }

		public string Color { get; set; }

		public DateTime? Startdate { get; set; }

		public DateTime? Enddate { get; set; }
        public virtual long? AssignedTo { get; set; }



    }
}