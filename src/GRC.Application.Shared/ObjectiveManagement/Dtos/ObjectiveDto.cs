
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.ObjectiveManagement.Dtos
{
    public class ObjectiveDto : AuditedEntityDto
    {
		public string Description { get; set; }
		public virtual bool IsLinked { get; set; }
		public virtual bool Favorite { get; set; }
		public bool IsArchieve { get; set; }
		public  int? LinkedObjectiveType { get; set; }

		public string AutoCode { get; set; }

		public string Score { get; set; }

		public string ObjectivePeriod { get; set; }

		public DateTime? FromDate { get; set; }

		public DateTime? ToDate { get; set; }

		public int? IsQuarterly { get; set; }

		public int? Progress { get; set; }

		public int? IsTeam { get; set; }


		 public int? ObjectiveLevelId { get; set; }

		 		 public long? OrganizationUnitId { get; set; }

		 		 public long? UserId { get; set; }

		 		 public int? TeamId { get; set; }
        public virtual string Title { get; set; }

        public virtual int? ResultType { get; set; }

        public virtual string ResultTypeName { get; set; }

        public virtual string StartValue { get; set; }

        public virtual string TargetValue { get; set; }

        public virtual int? Status { get; set; }


        public virtual DateTime? DueDate { get; set; }
        public virtual DateTime? StartDate { get; set; }

        public virtual DateTime? EndDate { get; set; }
        public virtual int? Duration { get; set; }


        public virtual long? AssignedTo { get; set; }



        public virtual int? ParentId { get; set; }


        public virtual int? LookAhead { get; set; }

        public virtual List<KeyResultDto> KeyResults { get; set; }

	}
}