
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditRiskHazardDto : AuditedEntityDto<int?>
    {
        public virtual string ELVData { get; set; }
        public virtual decimal? CELVFormulaValue { get; set; }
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

        public virtual decimal? ResidualRiskLikelihoodPercentage { get; set; }
        public virtual decimal? ResidualRiskLikelihoodCalculated { get; set; }

        public virtual decimal? ResidualRiskConsequenceMinPercentage { get; set; }
        public virtual decimal? ResidualRiskConsequenceMaxPercentage { get; set; }
        public virtual decimal? ResidualRiskConsequenceMinCalculated { get; set; }
        public virtual decimal? ResidualRiskConsequenceMaxCalculated { get; set; }
        public virtual decimal? ResidualRiskELV { get; set; }
        public virtual decimal? ResidualRiskReductionFactor { get; set; }

        public string ExistingControls { get; set; }
        public  string BaseMatrixLikelihood { get; set; }
        public  string ResidualMatrixLikelihood { get; set; }

        public  string BaseMatrixConsequences { get; set; }
        public  string ResidualMatrixConsequences { get; set; }

        public string BaseRiskRatingName { get; set; }
        public virtual string CurrentRiskRatingName { get; set; }

        public virtual string CurrentRiskRatingColor { get; set; }

        public virtual int? CurrentRiskMatrixToolId { get; set; }
        public virtual int? CurrentMatrixScore { get; set; }
        public virtual string CurrentMatrixLikelihood { get; set; }
        public virtual string CurrentMatrixConsequences { get; set; }


        public string BaseRiskRatingColor { get; set; }
		
		
		public int? BaseRiskMatrixToolId { get; set; }
		
		
		public int? IsBaseRiskAcceptable { get; set; }
		
		
		public int? IsContigencyPlan { get; set; }
		
		
		public string FilePath { get; set; }
		
		
		public string ContigencyPlan { get; set; }
		
		
		public string ResidualRiskRatingName { get; set; }
		
		public string ResidualRiskRatingColor { get; set; }
		public virtual int? NoOfControls { get; set; }
		public int? ResidualRiskMatrixToolId { get; set; }
		public virtual int? LKId { get; set; }
		public virtual int? BaseMatrixScore { get; set; }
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
        public virtual decimal? CELVFormulaValue { get; set; }
        public virtual decimal? IELVFormulaValue { get; set; }
        public virtual decimal? RELVFormulaValue { get; set; }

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

        public virtual decimal? ResidualRiskLikelihoodPercentage { get; set; }
        public virtual decimal? ResidualRiskLikelihoodCalculated { get; set; }

        public virtual decimal? ResidualRiskConsequenceMinPercentage { get; set; }
        public virtual decimal? ResidualRiskConsequenceMaxPercentage { get; set; }
        public virtual decimal? ResidualRiskConsequenceMinCalculated { get; set; }
        public virtual decimal? ResidualRiskConsequenceMaxCalculated { get; set; }
        public virtual decimal? ResidualRiskELV { get; set; }
        public virtual decimal? ResidualRiskReductionFactor { get; set; }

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
        public virtual int? CurrentMatrixScore { get; set; }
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


        public string ContigencyPlan { get; set; }


        public string ResidualRiskRatingName { get; set; }

        public string ResidualRiskRatingColor { get; set; }
        public virtual int? NoOfControls { get; set; }
        public int? ResidualRiskMatrixToolId { get; set; }
        public virtual int? LKId { get; set; }
        public virtual int? BaseMatrixScore { get; set; }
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

}