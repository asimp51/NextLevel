using System;
using Abp.Application.Services.Dto;

namespace GRC.TrainingManagement.Dtos
{
    public class SkillSetResultDto : EntityDto
    {
        public string SelfNotes { get; set; }

        public string ManagerNotes { get; set; }
        public  long? UserId { get; set; }
        public int SkillSetId { get; set; }


        public int? SelfAssessmentId { get; set; }

        public int? ManagerAssessmentId { get; set; }

        public DateTime CreationTime { get; set; }
		public string FileName { get; set; }

		public string URL { get; set; }

		public string FileExtension { get; set; }
		public string ContentType { get; set; }
		public byte[] Bytes { get; set; }

	}
}