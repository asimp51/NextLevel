using Abp.Application.Services.Dto;
using System;

namespace GRC.CalibrationManagement.Dtos
{
    public class GetAllCalibrationsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxUsageFrequencyFilter { get; set; }
		public int? MinUsageFrequencyFilter { get; set; }

		public string CalibrationMethodFilter { get; set; }

		public DateTime? MaxVerificationDateFilter { get; set; }
		public DateTime? MinVerificationDateFilter { get; set; }

		public int? MaxResultFilter { get; set; }
		public int? MinResultFilter { get; set; }

		public int? MaxCurrentStatusFilter { get; set; }
		public int? MinCurrentStatusFilter { get; set; }

		public string CommentsFilter { get; set; }

		public DateTime? MaxNextCalibrationDateFilter { get; set; }
		public DateTime? MinNextCalibrationDateFilter { get; set; }


		 public string EquipmentEquipmentNameFilter { get; set; }

		 
    }
}