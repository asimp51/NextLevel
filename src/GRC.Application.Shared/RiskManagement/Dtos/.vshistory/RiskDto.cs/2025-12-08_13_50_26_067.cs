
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
		public  string AutoCode { get; set; }
		public  int? RiskMatrixToolId { get; set; }

		public string Description { get; set; }
		public  DateTime? NextRiskDate { get; set; }
        public DateTime CreationTime { get; set; }


        public long? TenantId { get; set; }
        public long? UserId { get; set; }

        public int? RiskType { get; set; }
        public string RiskTypeName { get; set; }

        public int? RiskScope { get; set; }

		public DateTime? DueDate { get; set; }
		public int? Progress { get; set; }

		public long? ApprovalId { get; set; }

		public long? OrganizationUnitId { get; set; }
		public OrganizationUnitDto OrganizationUnitFk { get; set; }
		public UserEditDto UserFk { get; set; }

		public virtual List<RiskActivityDto> RiskActivities { get; set; }
        public string OrganizationUnitDisplayName { get; set; }
        public string UserName { get; set; }
        public string ToolName { get; set; }
        public virtual List<LegendKeyDto> LegendKeyList { get; set; }
        public virtual List<LikelihoodDto> LikelihoodList { get; set; }
        public virtual List<ConsequenceDto> ConsequencesList { get; set; }
        public List<RiskCountDto> RiskCounts { get; set; }
        public List<MatrixCellDto> MatrixCells { get; set; }
    }

    public class RiskCountDto
    {
        public int? BaseRiskScore { get; set; }
        public int? ResidualRiskScore { get; set; }
        public int BaseRiskCount { get; set; }
        public int ResidualRiskCount { get; set; }
    }

    public class MatrixCellDto
    {
        public int? LikelihoodId { get; set; }
        public int? ConsequenceId { get; set; }
        public int BaseRiskCount { get; set; }
        public int ResidualRiskCount { get; set; }
        public int Number { get; set; }
        public string BaseRiskColor { get; set; }
        public string ResidualRiskColor { get; set; }
    }
}