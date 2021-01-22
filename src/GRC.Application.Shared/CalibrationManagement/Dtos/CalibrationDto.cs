
using System;
using Abp.Application.Services.Dto;

namespace GRC.CalibrationManagement.Dtos
{
    public class CalibrationDto : EntityDto
    {
		public int UsageFrequency { get; set; }

		public string CalibrationMethod { get; set; }

		public DateTime VerificationDate { get; set; }

		public int Result { get; set; }

		public int CurrentStatus { get; set; }

		public string Comments { get; set; }

		public DateTime NextCalibrationDate { get; set; }


		 public int? EquipmentId { get; set; }

		 
    }
}