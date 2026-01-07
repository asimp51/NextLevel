
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditRiskControlDto : EntityDto<int?>
    {

		public string Description { get; set; }
		
		
		public string Color { get; set; }
		
		
		public int? ControlLimit { get; set; }

        // NEW: Control Details                                                                                                                                                                                    
        public string ControlName { get; set; }
        public string ControlCategory { get; set; }
        public string ControlType { get; set; }
        public string ControlFrequency { get; set; }
        public string ControlResponsibility { get; set; }
        public string ControlImpact { get; set; }

        // NEW: Assessment Data                                                                                                                                                                                    
        public string AssessmentMode { get; set; }
        public string Question1Answer { get; set; }
        public string Question2Answer { get; set; }
        public string Question3Answer { get; set; }
        public string Question4Answer { get; set; }

        public virtual long? Responsibility { get; set; }
        public int? RiskHazardId { get; set; }
		 
		 
    }
}