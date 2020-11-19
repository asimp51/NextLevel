using Abp.Application.Services.Dto;
using System;

namespace GRC.CalibrationManagement.Dtos
{
    public class GetAllCalibrationsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string DescriptionFilter { get; set; }

		public string ModelNoFilter { get; set; }

		public string ManufacturerFilter { get; set; }

		public string ManufacturerSerialFilter { get; set; }

		public DateTime? MaxDateReceivedFilter { get; set; }
		public DateTime? MinDateReceivedFilter { get; set; }

		public long? MaxCurrentLocationFilter { get; set; }
		public long? MinCurrentLocationFilter { get; set; }

		public int? MaxUsageFrequencyFilter { get; set; }
		public int? MinUsageFrequencyFilter { get; set; }

		public string CalibrationFrequencyFilter { get; set; }

		public string CalibrationMethodFilter { get; set; }

		public DateTime? MaxVerificationDateFilter { get; set; }
		public DateTime? MinVerificationDateFilter { get; set; }

		public long? MaxVerificationDoneByFilter { get; set; }
		public long? MinVerificationDoneByFilter { get; set; }

		public int? MaxResultFilter { get; set; }
		public int? MinResultFilter { get; set; }

		public int? MaxCurrentStatusFilter { get; set; }
		public int? MinCurrentStatusFilter { get; set; }

		public string CommentsFilter { get; set; }

		public DateTime? MaxNextCalibrationDateFilter { get; set; }
		public DateTime? MinNextCalibrationDateFilter { get; set; }



    }
}