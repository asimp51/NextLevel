using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.TrainingManagement.Dtos
{
    public class CreateOrEditTrainingRegisterDto : EntityDto<int?>
    {

        public int? Type { get; set; }
		public int? Duration { get; set; }

		public long? UserId { get; set; }
		public int? ParentId { get; set; }
		public List<string> MyUrls { get; set; }


		public string TrainerInfo { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }
		public string StartDateS { get; set; }

		public string EndDateS { get; set; }

		public string Location { get; set; }

        public DateTime? Expiry { get; set; }

        public string RenewalFrequency { get; set; }
		public  int? Frequency { get; set; }


		public string Notes { get; set; }

        public DateTime? BookingDate { get; set; }

        public string TrainingProvider { get; set; }

        public int? SelfAssessmentId { get; set; }

        public int? ManagerAssessmentId { get; set; }

        public string SelfNotes { get; set; }

        public string ManagerNoted { get; set; }

        public int? TrainingId { get; set; }

    }
}