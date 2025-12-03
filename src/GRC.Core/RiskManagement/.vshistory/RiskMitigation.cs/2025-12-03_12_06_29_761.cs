using GRC.RiskManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.RiskManagement
{
	[Table("RiskMitigations")]
    public class RiskMitigation : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int? ControlId { get; set; }
        public virtual int? ControlLimit { get; set; }

        public virtual string Description { get; set; }
 // NEW: Control Details                                                                                                                                                                                    
     public string ControlName { get; set; }                                                                                                                                                                    
     public string ControlCategory { get; set; }                                                                                                                                                                
     public string ControlType { get; set; }                                                                                                                                                                    
     public string ControlFrequency { get; set; }                                                                                                                                                               
     public string ControlResponsibility { get; set; }                                                                                                                                                          
                                                                                                                                                                                                                
     // NEW: Assessment Data                                                                                                                                                                                    
     public string AssessmentMode { get; set; }                                                                                                                                                                 
     public string Question1Answer { get; set; }                                                                                                                                                                
     public string Question2Answer { get; set; }                                                                                                                                                                
     public string Question3Answer { get; set; }                                                                                                                                                                
     public string Question4Answer { get; set; }                                                                                                                                                                
                                                                                                                                                                                                                
     // NEW: JSON Backup                                                                                                                                                                                        
     public string MitigationEvalData { get; set; }

        public bool? TaskAssigned { get; set; }

		public virtual int? RiskHazardId { get; set; }
		
        [ForeignKey("RiskHazardId")]
		public RiskHazard RiskHazardFk { get; set; }
		
    }
}