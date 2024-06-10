using Abp.Application.Services.Dto;
using System;

namespace GRC.TrainingManagement.Dtos
{
    public class GetAllTrainingRegistersInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public int? MaxTypeFilter { get; set; }
        public int? MinTypeFilter { get; set; }

        public string TrainerInfoFilter { get; set; }
		public int? UserId { get; set; }

		public DateTime? MaxStartDateFilter { get; set; }
        public DateTime? MinStartDateFilter { get; set; }

        public DateTime? MaxEndDateFilter { get; set; }
        public DateTime? MinEndDateFilter { get; set; }

        public string LocationFilter { get; set; }

        public DateTime? MaxExpiryFilter { get; set; }
        public DateTime? MinExpiryFilter { get; set; }

        public string RenewalFrequencyFilter { get; set; }

        public string NotesFilter { get; set; }

        public DateTime? MaxBookingDateFilter { get; set; }
        public DateTime? MinBookingDateFilter { get; set; }

        public string TrainingProviderFilter { get; set; }

        public int? MaxSelfAssessmentIdFilter { get; set; }
        public int? MinSelfAssessmentIdFilter { get; set; }

        public int? MaxManagerAssessmentIdFilter { get; set; }
        public int? MinManagerAssessmentIdFilter { get; set; }

        public string SelfNotesFilter { get; set; }

        public string ManagerNotedFilter { get; set; }

        public string TrainingTitleFilter { get; set; }

    }
}