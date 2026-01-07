using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using GRC.Authorization.Users;
using GRC.RiskManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GRC.RiskManagement
{
	[Table("RiskControls")]
    public class RiskControl : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Description { get; set; }
		
		public virtual string Color { get; set; }
		
		public virtual int? ControlLimit { get; set; }

        // NEW: Control Details                                                                                                                                                                                    
        public string ControlName { get; set; }
        public string ControlCategory { get; set; }
        public string ControlType { get; set; }
        public string ControlFrequency { get; set; }
        public string ControlResponsibility { get; set; }
        public string ControlImpact { get; set; }
        public virtual long? Responsibility { get; set; }

        [ForeignKey("Responsibility")]
        public User UserFk { get; set; }

        // NEW: Assessment Data                                                                                                                                                                                    
        public string AssessmentMode { get; set; }
        public string Question1Answer { get; set; }
        public string Question2Answer { get; set; }
        public string Question3Answer { get; set; }
        public string Question4Answer { get; set; }

        // NEW: JSON Backup                                                                                                                                                                                        
        public string ControlEvalData { get; set; }


        public virtual int? RiskHazardId { get; set; }
		
        [ForeignKey("RiskHazardId")]
		public RiskHazard RiskHazardFk { get; set; }
		
    }
}