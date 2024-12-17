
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

        public virtual int? BaseRiskLikelihoodPercentage { get; set; }
        public virtual int? BaseRiskLikelihoodCalculated { get; set; }

        public virtual int? BaseRiskConsequenceMinPercentage { get; set; }
        public virtual int? BaseRiskConsequenceMaxPercentage { get; set; }
        public virtual int? BaseRiskConsequenceMinCalculated { get; set; }
        public virtual int? BaseRiskConsequenceMaxCalculated { get; set; }
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public virtual int? BaseRiskELV { get; set; }
        public virtual int? BaseRiskReductionFactor { get; set; }


        public virtual int? CurrentRiskLikelihoodPercentage { get; set; }
        public virtual int? CurrentRiskLikelihoodCalculated { get; set; }

        public virtual int? CurrentRiskConsequenceMinPercentage { get; set; }
        public virtual int? CurrentRiskConsequenceMaxPercentage { get; set; }
        public virtual int? CurrentRiskConsequenceMinCalculated { get; set; }
        public virtual int? CurrentRiskConsequenceMaxCalculated { get; set; }
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public virtual int? CurrentRiskELV { get; set; }
        public virtual int? CurrentRiskReductionFactor { get; set; }

        public virtual int? ResidualRiskLikelihoodPercentage { get; set; }
        public virtual int? ResidualRiskLikelihoodCalculated { get; set; }

        public virtual int? ResidualRiskConsequenceMinPercentage { get; set; }
        public virtual int? ResidualRiskConsequenceMaxPercentage { get; set; }
        public virtual int? ResidualRiskConsequenceMinCalculated { get; set; }
        public virtual int? ResidualRiskConsequenceMaxCalculated { get; set; }
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public virtual int? ResidualRiskELV { get; set; }
        public virtual int? ResidualRiskReductionFactor { get; set; }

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
        public virtual int? CELVFormulaValue { get; set; }
        public virtual int? IELVFormulaValue { get; set; }
        public virtual int? RELVFormulaValue { get; set; }

        public virtual int? BaseRiskLikelihoodPercentage { get; set; }
        public virtual int? BaseRiskLikelihoodCalculated { get; set; }

        public virtual int? BaseRiskConsequenceMinPercentage { get; set; }
        public virtual int? BaseRiskConsequenceMaxPercentage { get; set; }
        public virtual int? BaseRiskConsequenceMinCalculated { get; set; }
        public virtual int? BaseRiskConsequenceMaxCalculated { get; set; }
        public virtual int? BaseRiskELV { get; set; }
        public virtual int? BaseRiskReductionFactor { get; set; }

        public virtual int? CurrentRiskLikelihoodPercentage { get; set; }
        public virtual int? CurrentRiskLikelihoodCalculated { get; set; }

        public virtual int? CurrentRiskConsequenceMinPercentage { get; set; }
        public virtual int? CurrentRiskConsequenceMaxPercentage { get; set; }
        public virtual int? CurrentRiskConsequenceMinCalculated { get; set; }
        public virtual int? CurrentRiskConsequenceMaxCalculated { get; set; }
        public virtual int? CurrentRiskELV { get; set; }
        public virtual int? CurrentRiskReductionFactor { get; set; }

        public virtual int? ResidualRiskLikelihoodPercentage { get; set; }
        public virtual int? ResidualRiskLikelihoodCalculated { get; set; }

        public virtual int? ResidualRiskConsequenceMinPercentage { get; set; }
        public virtual int? ResidualRiskConsequenceMaxPercentage { get; set; }
        public virtual int? ResidualRiskConsequenceMinCalculated { get; set; }
        public virtual int? ResidualRiskConsequenceMaxCalculated { get; set; }
        public virtual int? ResidualRiskELV { get; set; }
        public virtual int? ResidualRiskReductionFactor { get; set; }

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