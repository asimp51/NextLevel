using GRC.CalibrationManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.CalibrationManagement
{
	[Table("Calibrations")]
    public class Calibration : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
        public int? LocationId { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }
        public virtual string CalibrationCode { get; set; }

		public virtual int UsageFrequency { get; set; }
		
		public virtual int CalibrationFrequency { get; set; }
		
		public virtual string CalibrationMethod { get; set; }
		
		public virtual DateTime VerificationDate { get; set; }
		
		public virtual string VerificationDoneBy { get; set; }
		
		public virtual int Result { get; set; }
		
		public virtual int CurrentStatus { get; set; }
		
		public virtual string Comments { get; set; }
		
		public virtual DateTime NextCalibrationDate { get; set; }
		

		public virtual int? EquipmentId { get; set; }
		
        [ForeignKey("EquipmentId")]
		public Equipment EquipmentFk { get; set; }
		
    }
}