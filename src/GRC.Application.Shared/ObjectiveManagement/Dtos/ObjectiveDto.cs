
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

		public string ObjectiveCode { get; set; }

		public string Score { get; set; }

		public string ObjectivePeriod { get; set; }

		public DateTime? FromDate { get; set; }

		public DateTime? ToDate { get; set; }

		public int? IsQuarterly { get; set; }

		public int? Progress { get; set; }

		public int? IsTeam { get; set; }


		 public int? ObjectiveLevelId { get; set; }

		 		 public long OrganizationUnitId { get; set; }

		 		 public long? UserId { get; set; }

		 		 public int? TeamId { get; set; }

		public virtual List<KeyResultDto> KeyResults { get; set; }

	}
}