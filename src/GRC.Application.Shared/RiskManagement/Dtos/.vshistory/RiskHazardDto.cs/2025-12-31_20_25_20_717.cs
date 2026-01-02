
using Abp.Application.Services.Dto;
using GRC.Authorization.Users.Dto;
using GRC.MRM.Dtos;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace GRC.RiskManagement.Dtos
{
    public class RiskHazardDto : EntityDto
    {
		public string Description { get; set; }
        public int? Status { get; set; }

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

        public virtual int? CurrentMatrixScore { get; set; }

        public virtual int? BaseMatrixScore { get; set; }
        public virtual string ResidualMatrixScoreFormula { get; set; }
        public virtual string CurrentMatrixScoreFormula { get; set; }

        public virtual string BaseMatrixScoreFormula { get; set; }
        public virtual int? ResidualMatrixScore { get; set; }
        public virtual int? CurrentRiskMatrixToolId { get; set; }
        public virtual string CurrentMatrixLikelihood { get; set; }
        public virtual string CurrentMatrixConsequences { get; set; }
		public long? RiskOwner { get; set; }
		public  bool? TaskAssigned { get; set; }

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

        // Risk Exposure - Mitigation Progress Tracking
        public virtual int OpenMitigations { get; set; }
        public virtual int CompletedMitigations { get; set; }
        public virtual int TotalMitigations { get; set; }

        // Calculated Properties - Mitigation Progress
        public decimal MitigationProgress => TotalMitigations > 0
            ? Math.Round((decimal)CompletedMitigations / TotalMitigations * 100, 0)
            : 100;

        public string ProgressBarVisual
        {
            get
            {
                int filledSegments = (int)Math.Round(MitigationProgress / 20);
                return new string('▰', filledSegments) + new string('▱', 5 - filledSegments);
            }
        }

        public string ProgressStatus
        {
            get
            {
                if (OpenMitigations == 0 && TotalMitigations > 0) return "🟢 Complete";
                if (MitigationProgress >= 80) return "🟡 Almost Complete";
                if (MitigationProgress >= 50) return "🟡 In Progress";
                if (MitigationProgress > 0) return "🟡 Started";
                if (TotalMitigations == 0) return "⚪ No Controls Planned";
                return "🟡 Needs Attention";
            }
        }

        // Calculated Properties - Actual Risk Score
        public int? ActualMatrixScore
        {
            get
            {
                // If no mitigation tasks exist, use Current score
                if (TotalMitigations == 0)
                    return CurrentMatrixScore;

                // If has open tasks, still at Current risk level
                if (OpenMitigations > 0)
                    return CurrentMatrixScore;

                // All tasks completed, achieved Residual risk level
                return ResidualMatrixScore ?? CurrentMatrixScore;
            }
        }

        public decimal ActualScoreNormalized => (ActualMatrixScore ?? 0) / 25m * 100m;

        public string ActualRiskRatingColor
        {
            get
            {
                var score = ActualScoreNormalized;
                if (score >= 80)
                    return "🔴";
                if (score >= 60)
                    return "🟠";
                if (score >= 40)
                    return "🟡";
                return "🟢";
            }
        }

        public virtual string ReasonForChange { get; set; }
        public virtual string ELVData { get; set; }
        public virtual decimal? CELVFormulaValue { get; set; }
        public virtual decimal? IELVFormulaValue { get; set; }
        public virtual decimal? RELVFormulaValue { get; set; }
        public bool IsPublish { get; set; }

        public virtual decimal? BaseRiskLikelihoodPercentage { get; set; }
        public virtual decimal? BaseRiskLikelihoodCalculated { get; set; }

        public virtual decimal? BaseRiskConsequenceMinPercentage { get; set; }
        public virtual decimal? BaseRiskConsequenceMaxPercentage { get; set; }
        public virtual decimal? BaseRiskConsequenceMinCalculated { get; set; }
        public virtual decimal? BaseRiskConsequenceMaxCalculated { get; set; }
        public virtual decimal? BaseRiskELV { get; set; }
        public virtual decimal? BaseRiskReductionFactor { get; set; }

        

        public virtual decimal? CurrentRiskLikelihoodPercentage { get; set; }
        public virtual decimal? CurrentRiskLikelihoodCalculated { get; set; }

        public virtual decimal? CurrentRiskConsequenceMinPercentage { get; set; }
        public virtual decimal? CurrentRiskConsequenceMaxPercentage { get; set; }
        public virtual decimal? CurrentRiskConsequenceMinCalculated { get; set; }
        public virtual decimal? CurrentRiskConsequenceMaxCalculated { get; set; }
        public virtual decimal? CurrentRiskELV { get; set; }
        public virtual decimal? CurrentRiskReductionFactor { get; set; }

    
        public virtual string FileExtension { get; set; }
        public virtual string ContentType { get; set; }

        public virtual string FileName { get; set; }

        public virtual int? FileSize { get; set; }

        public virtual int? LKId { get; set; }
  


        public virtual string BaseMatrixLikelihood { get; set; }
        public virtual string ResidualMatrixLikelihood { get; set; }


        public virtual string BaseMatrixConsequences { get; set; }
        public virtual string ResidualMatrixConsequences { get; set; }

        public virtual DateTime? DueDate { get; set; }
        public virtual string Code { get; set; }

        

        public virtual decimal? ResidualRiskLikelihoodPercentage { get; set; }
        public virtual decimal? ResidualRiskLikelihoodCalculated { get; set; }

        public virtual decimal? ResidualRiskConsequenceMinPercentage { get; set; }
        public virtual decimal? ResidualRiskConsequenceMaxPercentage { get; set; }
        public virtual decimal? ResidualRiskConsequenceMinCalculated { get; set; }
        public virtual decimal? ResidualRiskConsequenceMaxCalculated { get; set; }
        public virtual decimal? ResidualRiskELV { get; set; }
        public virtual decimal? ResidualRiskReductionFactor { get; set; }


        public virtual int? BaseRiskChangeReasonId { get; set; }

        public virtual int? ResidualRiskChangeReasonId { get; set; }



        public virtual int? Currency { get; set; }

        public virtual string CurrencyName { get; set; }
        public virtual int? CapitalType { get; set; }

        public virtual decimal? Capital { get; set; }
        public virtual decimal? Impact { get; set; }

     



        public virtual int? ApproverId { get; set; }

        public virtual DateTime? ApprovalDate { get; set; }
        public virtual int? ApprovalStatus { get; set; }
        public virtual string ApprovalHistory { get; set; }

        // Status Field (uses IsLegelConcern field in database)
        // This will be mapped from IsLegelConcern
        public virtual int? Status { get; set; }

        // Calculated Status Properties
        // These are populated by the AppService based on RiskHazardStatusHelper
        public string StatusName { get; set; }
        public string StatusIcon { get; set; }
        public string StatusBadgeClass { get; set; }
        public bool IsEscalated { get; set; }
        public bool IsActiveWork { get; set; }
        public bool IsStatusCompleted { get; set; }

    }
}