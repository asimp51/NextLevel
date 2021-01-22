
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.CalibrationManagement.Dtos
{
    public class CreateOrEditCalibrationDto : EntityDto<int?>
    {

		public int UsageFrequency { get; set; }
		
		
		public int CalibrationFrequency { get; set; }
		
		
		public string CalibrationMethod { get; set; }
		
		
		public DateTime VerificationDate { get; set; }
		
		
		public string VerificationDoneBy { get; set; }
		
		
		public int Result { get; set; }
		
		
		public int CurrentStatus { get; set; }
		
		
		public string Comments { get; set; }
		
		
		public DateTime NextCalibrationDate { get; set; }
		
		
		 public int? EquipmentId { get; set; }
		 
		 
    }
}