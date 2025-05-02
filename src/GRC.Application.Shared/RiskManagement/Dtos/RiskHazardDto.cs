
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using GRC.Authorization.Users.Dto;
using GRC.MRM.Dtos;

namespace GRC.RiskManagement.Dtos
{
    public class RiskHazardDto : EntityDto
    {
		public string Description { get; set; }

		public int? IsLegelConcern { get; set; }

		public string ExistingControls { get; set; }

		public string BaseRiskRatingName { get; set; }

		public string BaseRiskRatingColor { get; set; }

		public int? BaseRiskMatrixToolId { get; set; }

		public int? IsBaseRiskAcceptable { get; set; }

		public int? IsContigencyPlan { get; set; }
        public virtual string AutoCode { get; set; }

        public string FilePath { get; set; }

		public string ContigencyPlan { get; set; }
        public DateTime? NextRiskDate { get; set; }

        public string ResidualRiskRatingName { get; set; }
        public virtual int? Progress { get; set; }

        public string ResidualRiskRatingColor { get; set; }

		public int? ResidualRiskMatrixToolId { get; set; }

		public int? IsResidualRiskAcceptable { get; set; }
        public virtual string CurrentRiskRatingName { get; set; }

        public virtual string CurrentRiskRatingColor { get; set; }

        public virtual int? CurrentRiskMatrixToolId { get; set; }
        public virtual int? CurrentMatrixScore { get; set; }
        public virtual string CurrentMatrixLikelihood { get; set; }
        public virtual string CurrentMatrixConsequences { get; set; }
        public int? BaseMatrixScore { get; set; }
		public long? RiskOwner { get; set; }
		public  bool? TaskAssigned { get; set; }

		public int? ResidualMatrixScore { get; set; }
		public int? RiskImpactId { get; set; }

		 		 public int? RiskTypeId { get; set; }

		 		 public int? RiskActivityId { get; set; }
		public RiskTypeDto RiskTypeFk { get; set; }

        public UserEditDto UserFk { get; set; }
        public RiskImpactDto RiskImpactFk { get; set; }
        public virtual int? RiskMitigationCount { get; set; }
        public virtual int? RiskControlCount { get; set; }
        public virtual int? TodolistCount { get; set; }

        public virtual List<RiskMitigationDto> RiskMitigations { get; set; }
		public virtual List<RiskControlDto> RiskControls { get; set; }
        public virtual List<RiskPostMitigationDto> RiskPostMitigations { get; set; }

        public virtual List<RiskHazardResponsibiltyDto> RiskHazardResponsibilties { get; set; }

		public virtual List<TodolistDto> Todolists { get; set; }
       

    }
}