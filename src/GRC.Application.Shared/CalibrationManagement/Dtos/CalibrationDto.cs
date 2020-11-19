
using System;
using Abp.Application.Services.Dto;

namespace GRC.CalibrationManagement.Dtos
{
    public class CalibrationDto : EntityDto
    {
		public string Description { get; set; }

		public string ModelNo { get; set; }

		public string Manufacturer { get; set; }

		public string ManufacturerSerial { get; set; }

		public DateTime DateReceived { get; set; }

		public long CurrentLocation { get; set; }

		public int UsageFrequency { get; set; }

		public string CalibrationFrequency { get; set; }

		public string CalibrationMethod { get; set; }

		public DateTime VerificationDate { get; set; }

		public long VerificationDoneBy { get; set; }

		public int Result { get; set; }

		public int CurrentStatus { get; set; }

		public string Comments { get; set; }

		public DateTime NextCalibrationDate { get; set; }



    }
}