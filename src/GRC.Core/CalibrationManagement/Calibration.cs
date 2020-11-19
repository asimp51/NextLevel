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
			

		public virtual string Description { get; set; }
		
		public virtual string ModelNo { get; set; }
		
		public virtual string Manufacturer { get; set; }
		
		public virtual string ManufacturerSerial { get; set; }
		
		public virtual DateTime DateReceived { get; set; }
		
		public virtual long CurrentLocation { get; set; }
		
		public virtual int UsageFrequency { get; set; }
		
		public virtual string CalibrationFrequency { get; set; }
		
		public virtual string CalibrationMethod { get; set; }
		
		public virtual DateTime VerificationDate { get; set; }
		
		public virtual long VerificationDoneBy { get; set; }
		
		public virtual int Result { get; set; }
		
		public virtual int CurrentStatus { get; set; }
		
		public virtual string Comments { get; set; }
		
		public virtual DateTime NextCalibrationDate { get; set; }
		

    }
}