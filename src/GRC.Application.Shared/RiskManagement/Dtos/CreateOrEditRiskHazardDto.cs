
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditRiskHazardDto : AuditedEntityDto<int?>
    {
        public virtual string ELVData { get; set; }
        public bool IsEREsclate { get; set; }
        public virtual int? ApprovalStatus { get; set; }


        public virtual decimal? CELVFormulaValue { get; set; }
        public string RiskTypeTitle { get; set; }

        public virtual decimal? IELVFormulaValue { get; set; }
        public virtual decimal? RELVFormulaValue { get; set; }
        public bool IsPublish { get; set; }
        public List<CreateOrEditRiskHazardDto> Hazards { get; set; }
		public List<CreateOrEditRiskMitigationDto> Mitigation { get; set; }
		public List<CreateOrEditRiskControlDto> Control { get; set; }
        public List<CreateOrEditRiskPostMitigationDto> Cause { get; set; }

        public List<CreateOrEditRiskPostMitigationDto> Consequence { get; set; }
        public List<CreateOrEditRiskPostMitigationDto> PostMitigation { get; set; }


        public List<long?> MemberedParticipant { get; set; }
		public  long? RiskOwner { get; set; }
        public virtual int? BaseRiskChangeReasonId { get; set; }
        public virtual int? Progress { get; set; }

        public virtual int? ResidualRiskChangeReasonId { get; set; }
        public string Description { get; set; }
		public virtual DateTime? NextRiskDate { get; set; }


		public int? IsLegelConcern { get; set; }

        public virtual int? BaseRiskLikelihoodPercentage { get; set; } = 0;
        public virtual int? BaseRiskLikelihoodCalculated { get; set; } = 0;

        public virtual int? BaseRiskConsequenceMinPercentage { get; set; } = 0;
        public virtual int? BaseRiskConsequenceMaxPercentage { get; set; } = 0;
        public virtual int? BaseRiskConsequenceMinCalculated { get; set; } = 0;
        public virtual int? BaseRiskConsequenceMaxCalculated { get; set; } = 0;
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public virtual int? BaseRiskELV { get; set; } = 0;
        public virtual int? BaseRiskReductionFactor { get; set; } = 0;


        public virtual int? CurrentRiskLikelihoodPercentage { get; set; } = 0;
        public virtual int? CurrentRiskLikelihoodCalculated { get; set; } = 0;

        public virtual int? CurrentRiskConsequenceMinPercentage { get; set; } = 0;
        public virtual int? CurrentRiskConsequenceMaxPercentage { get; set; } = 0;
        public virtual int? CurrentRiskConsequenceMinCalculated { get; set; } = 0;
        public virtual int? CurrentRiskConsequenceMaxCalculated { get; set; } = 0;
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public virtual int? CurrentRiskELV { get; set; } = 0;
        public virtual int? CurrentRiskReductionFactor { get; set; } = 0;

        public virtual int? ResidualRiskLikelihoodPercentage { get; set; } = 0;
        public virtual int? ResidualRiskLikelihoodCalculated { get; set; } = 0;

        public virtual int? ResidualRiskConsequenceMinPercentage { get; set; } = 0;
        public virtual int? ResidualRiskConsequenceMaxPercentage { get; set; } = 0;
        public virtual int? ResidualRiskConsequenceMinCalculated { get; set; } = 0;
        public virtual int? ResidualRiskConsequenceMaxCalculated { get; set; } = 0;
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public virtual int? ResidualRiskELV { get; set; } = 0;
        public virtual int? ResidualRiskReductionFactor { get; set; } = 0;

        public string ExistingControls { get; set; }
        public  string BaseMatrixLikelihood { get; set; }
        public  string ResidualMatrixLikelihood { get; set; }

        public  string BaseMatrixConsequences { get; set; }
        public  string ResidualMatrixConsequences { get; set; }

        public string BaseRiskRatingName { get; set; }
        public virtual string CurrentRiskRatingName { get; set; }

        public virtual string CurrentRiskRatingColor { get; set; }

        public virtual int? CurrentRiskMatrixToolId { get; set; }
        public virtual string CurrentMatrixLikelihood { get; set; }
        public virtual string CurrentMatrixConsequences { get; set; }


        public string BaseRiskRatingColor { get; set; }
		
		
		public int? BaseRiskMatrixToolId { get; set; }
		
		
		public int? IsBaseRiskAcceptable { get; set; }
		
		
		public int? IsContigencyPlan { get; set; }
		
		
		public string FilePath { get; set; }

        public virtual string FileExtension { get; set; }

        public string ContigencyPlan { get; set; }
		
		
		public string ResidualRiskRatingName { get; set; }
		
		public string ResidualRiskRatingColor { get; set; }
		public virtual int? NoOfControls { get; set; }
		public int? ResidualRiskMatrixToolId { get; set; }
		public virtual int? LKId { get; set; }
        public virtual int? CurrentMatrixScore { get; set; }

        public virtual int? BaseMatrixScore { get; set; }
        public virtual string ResidualMatrixScoreFormula { get; set; }
        public virtual string CurrentMatrixScoreFormula { get; set; }

        public virtual string BaseMatrixScoreFormula { get; set; }
        public virtual int? ResidualMatrixScore { get; set; }

        public int? IsResidualRiskAcceptable { get; set; }
		public bool CheckIsRisk { get; set; }

		

		 public int? RiskImpactId { get; set; }
		 
		 		 public int? RiskTypeId { get; set; }
		 
		 		 public int? RiskActivityId { get; set; }
		public RiskImpactDto RiskImpactFk { get; set; }
	

		public RiskTypeDto RiskTypeFk { get; set; }

		public virtual List<RiskMitigationDto> RiskMitigations { get; set; }
		public virtual List<RiskHazardResponsibiltyDto> RiskHazardResponsibilties { get; set; }
	}

    public class EditRiskHazardDto : EntityDto<int?>
    {
        public bool IsPublish { get; set; }

        public List<CreateOrEditRiskHazardDto> Hazards { get; set; }

        public List<CreateOrEditRiskMitigationDto> Mitigation { get; set; }
        public List<CreateOrEditRiskControlDto> Control { get; set; }

        public List<CreateOrEditRiskPostMitigationDto> Cause { get; set; }
        public List<CreateOrEditRiskPostMitigationDto> Consequence { get; set; }

        public List<EstimatedLossValueDto> ELVList { get; set; }
        public List<CreateOrEditRiskPostMitigationDto> PostMitigation { get; set; }
        public virtual string ELVData { get; set; }
        public virtual int? CELVFormulaValue { get; set; } = 0;
        public virtual int? IELVFormulaValue { get; set; } = 0;
        public virtual int? RELVFormulaValue { get; set; } = 0;

        public virtual int? BaseRiskLikelihoodPercentage { get; set; } = 0;
        public virtual int? BaseRiskLikelihoodCalculated { get; set; } = 0;

        public virtual int? BaseRiskConsequenceMinPercentage { get; set; } = 0;
        public virtual int? BaseRiskConsequenceMaxPercentage { get; set; } = 0;
        public virtual int? BaseRiskConsequenceMinCalculated { get; set; } = 0;
        public virtual int? BaseRiskConsequenceMaxCalculated { get; set; } = 0;
        public virtual int? BaseRiskELV { get; set; } = 0;
        public virtual int? BaseRiskReductionFactor { get; set; } = 0;

        public virtual int? CurrentRiskLikelihoodPercentage { get; set; } = 0;
        public virtual int? CurrentRiskLikelihoodCalculated { get; set; } = 0;

        public virtual int? CurrentRiskConsequenceMinPercentage { get; set; } = 0;
        public virtual int? CurrentRiskConsequenceMaxPercentage { get; set; } = 0;
        public virtual int? CurrentRiskConsequenceMinCalculated { get; set; } = 0;
        public virtual int? CurrentRiskConsequenceMaxCalculated { get; set; } = 0;
        public virtual int? CurrentRiskELV { get; set; } = 0;
        public virtual int? CurrentRiskReductionFactor { get; set; } = 0;

        public virtual int? ResidualRiskLikelihoodPercentage { get; set; } = 0;
        public virtual int? ResidualRiskLikelihoodCalculated { get; set; } = 0;

        public virtual int? ResidualRiskConsequenceMinPercentage { get; set; } = 0;
        public virtual int? ResidualRiskConsequenceMaxPercentage { get; set; } = 0;
        public virtual int? ResidualRiskConsequenceMinCalculated { get; set; } = 0;
        public virtual int? ResidualRiskConsequenceMaxCalculated { get; set; } = 0;
        public virtual int? ResidualRiskELV { get; set; } = 0;
        public virtual int? ResidualRiskReductionFactor { get; set; } = 0;

        //public DateTime? LastModificationTime { get; set; }

        ////
        //// Summary:
        ////     Last modifier user of this entity.
        //public long? LastModifierUserId { get; set; }
        public List<long?> MemberedParticipant { get; set; }
        public long? RiskOwner { get; set; }
        public virtual int? BaseRiskChangeReasonId { get; set; }
        public virtual int? Progress { get; set; }

        public virtual int? ResidualRiskChangeReasonId { get; set; }
        public string Description { get; set; }
        public virtual DateTime? NextRiskDate { get; set; }


        public int? IsLegelConcern { get; set; }


        public string ExistingControls { get; set; }
        public string BaseMatrixLikelihood { get; set; }
        public string ResidualMatrixLikelihood { get; set; }
        public virtual string CurrentMatrixLikelihood { get; set; }

        public string BaseMatrixConsequences { get; set; }
        public string ResidualMatrixConsequences { get; set; }
        public virtual string CurrentMatrixConsequences { get; set; }

        public string BaseRiskRatingName { get; set; }
        public virtual string CurrentRiskRatingName { get; set; }

        public virtual string CurrentRiskRatingColor { get; set; }

        public virtual int? CurrentRiskMatrixToolId { get; set; }

        public string BaseRiskRatingColor { get; set; }


        public int? BaseRiskMatrixToolId { get; set; }


        public int? IsBaseRiskAcceptable { get; set; }


        public int? IsContigencyPlan { get; set; }


        public string FilePath { get; set; }

        public virtual string FileExtension { get; set; }

        public string ContigencyPlan { get; set; }


        public string ResidualRiskRatingName { get; set; }

        public string ResidualRiskRatingColor { get; set; }
        public virtual int? NoOfControls { get; set; }
        public int? ResidualRiskMatrixToolId { get; set; }
        public virtual int? LKId { get; set; }
        public virtual int? CurrentMatrixScore { get; set; }

        public virtual int? BaseMatrixScore { get; set; }
        public virtual string ResidualMatrixScoreFormula { get; set; }
        public virtual string CurrentMatrixScoreFormula { get; set; }

        public virtual string BaseMatrixScoreFormula { get; set; }
        public virtual int? ResidualMatrixScore { get; set; }
        public int? IsResidualRiskAcceptable { get; set; }
        public bool CheckIsRisk { get; set; }



        public int? RiskImpactId { get; set; }

        public int? RiskTypeId { get; set; }

        public int? RiskActivityId { get; set; }
        public RiskImpactDto RiskImpactFk { get; set; }


        public RiskTypeDto RiskTypeFk { get; set; }

        public virtual List<RiskMitigationDto> RiskMitigations { get; set; }
        public virtual List<RiskHazardResponsibiltyDto> RiskHazardResponsibilties { get; set; }

        public virtual int? ApproverId { get; set; }

        public virtual DateTime? ApprovalDate { get; set; }
        public virtual int? ApprovalStatus { get; set; }
        public virtual string ApprovalHistory { get; set; }
        public string CustomData { get; set; }

    }

    public class ControlEffectivenessDto
    {
        public int? ControlLimit { get; set; }
        public string ControlName { get; set; }
        public string ControlCategory { get; set; }
        public string ControlType { get; set; }
        public string ControlFrequency { get; set; }
        public long? Responsibility { get; set; }
        public string AssessmentMode { get; set; }
        public string Question1Answer { get; set; }
        public string Question2Answer { get; set; }
        public string Question3Answer { get; set; }
        public string Question4Answer { get; set; }
        public string ControlImpact { get; set; }

    }

    public class SaveEffectivenessInput
    {
        public int? ControlId { get; set; }

        public string Description { get; set; }

        public int? ControlLimit { get; set; } // 1-4

        public int? RiskHazardId { get; set; }
        public bool IsMitigation { get; set; }
        public virtual long? Responsibility { get; set; }


        public string ControlCategory { get; set; }
        public string ControlType { get; set; }
        public string ControlFrequency { get; set; }
        public string ControlResponsibility { get; set; }

        public string AssessmentMode { get; set; }  // 'quick' or 'advanced'
        public string Question1Answer { get; set; }
        public string Question2Answer { get; set; }
        public string Question3Answer { get; set; }
        public string Question4Answer { get; set; }
        public string ControlImpact { get; set; }

    }


    public class ApprovalHistory
    {
        public int? ApproverId { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public int? ApprovalStatus { get; set; }
        public int? MasterRecordId { get; set; }
        public long[] UserIds { get; set; }
        
        public string Body { get; set; }
        public int? ModuleId { get; set; }

    }
}