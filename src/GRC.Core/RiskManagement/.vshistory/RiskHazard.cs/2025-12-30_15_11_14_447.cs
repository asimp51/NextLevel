using GRC.RiskManagement;
using GRC.RiskManagement;
using GRC.RiskManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using GRC.MOC;
using System.Collections.Generic;
using GRC.MRM;
using GRC.Authorization.Users;

namespace GRC.RiskManagement
{
	[Table("RiskHazards")]
    public class RiskHazard : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }
        public virtual string Description { get; set; }
        public virtual string ReasonForChange { get; set; }
        public virtual string ELVData { get; set; }
        public virtual decimal? CELVFormulaValue { get; set; }
        public virtual decimal? IELVFormulaValue { get; set; }
        public virtual decimal? RELVFormulaValue { get; set; }
        public bool IsPublish { get; set; }
        public string ERJsonQuestion { get; set; }

        public string ERJsonQuestionLevel1 { get; set; }
        public string ERJsonQuestionLevel2 { get; set; }

        public string ERJsonAuditWithApproval { get; set; }

        public bool IsEREsclate { get; set; }

        public virtual int? IsLegelConcern { get; set; }
		
		public virtual string ExistingControls { get; set; }
		
		public virtual string BaseRiskRatingName { get; set; }
		
		public virtual string BaseRiskRatingColor { get; set; }
		
		public virtual int? BaseRiskMatrixToolId { get; set; }
        public virtual decimal? BaseRiskLikelihoodPercentage { get; set; }
        public virtual decimal? BaseRiskLikelihoodCalculated { get; set; }

        public virtual decimal? BaseRiskConsequenceMinPercentage { get; set; }
        public virtual decimal? BaseRiskConsequenceMaxPercentage { get; set; }
        public virtual decimal? BaseRiskConsequenceMinCalculated { get; set; }
        public virtual decimal? BaseRiskConsequenceMaxCalculated { get; set; }
        public virtual decimal? BaseRiskELV { get; set; }
        public virtual decimal? BaseRiskReductionFactor { get; set; }

        public virtual string CurrentRiskRatingName { get; set; }

        public virtual string CurrentRiskRatingColor { get; set; }

        public virtual int? CurrentRiskMatrixToolId	{get; set;}

        public virtual decimal? CurrentRiskLikelihoodPercentage { get; set; }
        public virtual decimal? CurrentRiskLikelihoodCalculated { get; set; }

        public virtual decimal? CurrentRiskConsequenceMinPercentage { get; set; }
        public virtual decimal? CurrentRiskConsequenceMaxPercentage { get; set; }
        public virtual decimal? CurrentRiskConsequenceMinCalculated { get; set; }
        public virtual decimal? CurrentRiskConsequenceMaxCalculated { get; set; }
        public virtual decimal? CurrentRiskELV { get; set; }
        public virtual decimal? CurrentRiskReductionFactor { get; set; }

        public virtual int? Progress { get; set; }

        public virtual int? IsBaseRiskAcceptable { get; set; }
		public virtual int? NoOfControls { get; set; }
		public virtual bool? TaskAssigned { get; set; }


		public virtual int? IsContigencyPlan { get; set; }
		public virtual DateTime? NextRiskDate { get; set; }

		public virtual string FilePath { get; set; }
		public virtual string FileExtension { get; set; }
        public virtual string ContentType { get; set; }

        public virtual string FileName { get; set; }

		public virtual int? FileSize { get; set; }

		public virtual int? LKId { get; set; }
        public virtual int? CurrentMatrixScore { get; set; }

        public virtual int? BaseMatrixScore { get; set; }
        public virtual string ResidualMatrixScoreFormula { get; set; }
        public virtual string CurrentMatrixScoreFormula { get; set; }

        public virtual string BaseMatrixScoreFormula { get; set; }
		public virtual int? ResidualMatrixScore { get; set; }

        public virtual string CurrentMatrixLikelihood { get; set; }

        public virtual string BaseMatrixLikelihood { get; set; }
        public virtual string ResidualMatrixLikelihood { get; set; }

        public virtual string CurrentMatrixConsequences { get; set; }

        public virtual string BaseMatrixConsequences { get; set; }
        public virtual string ResidualMatrixConsequences { get; set; }

        public virtual DateTime? DueDate { get; set; }
		public virtual string Code { get; set; }

		public virtual string ContigencyPlan { get; set; }
		
		public virtual string ResidualRiskRatingName { get; set; }
		
		public virtual string ResidualRiskRatingColor { get; set; }
		
		public virtual int? ResidualRiskMatrixToolId { get; set; }

        public virtual decimal? ResidualRiskLikelihoodPercentage { get; set; }
        public virtual decimal? ResidualRiskLikelihoodCalculated { get; set; }

        public virtual decimal? ResidualRiskConsequenceMinPercentage { get; set; }
        public virtual decimal? ResidualRiskConsequenceMaxPercentage { get; set; }
        public virtual decimal? ResidualRiskConsequenceMinCalculated { get; set; }
        public virtual decimal? ResidualRiskConsequenceMaxCalculated { get; set; }
        public virtual decimal? ResidualRiskELV { get; set; }
        public virtual decimal? ResidualRiskReductionFactor { get; set; }

        public virtual int? IsResidualRiskAcceptable { get; set; }
		

		public virtual int? RiskImpactId { get; set; }
		
        [ForeignKey("RiskImpactId")]
		public RiskImpact RiskImpactFk { get; set; }

        public virtual int? BaseRiskChangeReasonId { get; set; }

        public virtual int? ResidualRiskChangeReasonId { get; set; }

        
        public virtual int? RiskTypeId { get; set; }
		
        [ForeignKey("RiskTypeId")]
		public RiskType RiskTypeFk { get; set; }

		public virtual long? RiskOwner { get; set; }

        public virtual int? Currency { get; set; }

        public virtual string CurrencyName { get; set; }
        public virtual int? CapitalType { get; set; }

        public virtual decimal? Capital { get; set; }
        public virtual decimal? Impact { get; set; }

        [ForeignKey("RiskOwner")]
		public User UserFk { get; set; }

		public virtual int? RiskActivityId { get; set; }
		
        [ForeignKey("RiskActivityId")]
		public RiskActivity RiskActivityFk { get; set; }

		public virtual int? ManagementOfChangeId { get; set; }

		[ForeignKey("ManagementOfChangeId")]
		public ManagementOfChange ManagementOfChangeFk { get; set; }
		public virtual List<RiskMitigation> RiskMitigations { get; set; }

		public virtual List<RiskControl> RiskControls { get; set; }
        public virtual List<RiskCause> RiskCauses { get; set; }
        public virtual List<RiskConsequence> RiskConsequences { get; set; }
        public virtual List<RiskPostMitigation> RiskPostMitigations { get; set; }

        public virtual List<RiskHazardResponsibilty> RiskHazardResponsibilties { get; set; }



        public virtual int? ApproverId { get; set; }

        public virtual DateTime? ApprovalDate { get; set; }
        public virtual int? ApprovalStatus { get; set; }
        public virtual string ApprovalHistory { get; set; }


    }
}