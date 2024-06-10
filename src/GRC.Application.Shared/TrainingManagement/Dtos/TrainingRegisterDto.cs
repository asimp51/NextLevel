using System;
using Abp.Application.Services.Dto;

namespace GRC.TrainingManagement.Dtos
{
    public class TrainingRegisterDto : EntityDto
    {
        public int? Type { get; set; }

        public string TrainerInfo { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string Location { get; set; }

        public DateTime? Expiry { get; set; }

        public string RenewalFrequency { get; set; }

        public string Notes { get; set; }

        public DateTime? BookingDate { get; set; }

        public string TrainingProvider { get; set; }

        public int? SelfAssessmentId { get; set; }

        public int? ManagerAssessmentId { get; set; }

        public string SelfNotes { get; set; }

        public string ManagerNoted { get; set; }

        public int? TrainingId { get; set; }
        public string FileName { get; set; }

        public string URL { get; set; }

        public string FileExtension { get; set; }
        public string ContentType { get; set; }
        public byte[] Bytes { get; set; }


    }
}