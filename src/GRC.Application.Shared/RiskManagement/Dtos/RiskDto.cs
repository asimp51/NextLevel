
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using GRC.Authorization.Users.Dto;
using GRC.Organizations.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class RiskDto : AuditedEntityDto
    {
		public string Title { get; set; }
		public  string RiskCode { get; set; }
		public  int? RiskMatrixToolId { get; set; }

		public string Description { get; set; }
		public  DateTime? NextRiskDate { get; set; }

		public int? RiskType { get; set; }

		public int? RiskScope { get; set; }

		public DateTime? DueDate { get; set; }
		public int? Progress { get; set; }

		public long? ApprovalId { get; set; }

		public long? OrganizationUnitId { get; set; }
		public OrganizationUnitDto OrganizationUnitFk { get; set; }
		public UserListDto UserFk { get; set; }

		public virtual List<RiskActivityDto> RiskActivities { get; set; }


	}
}