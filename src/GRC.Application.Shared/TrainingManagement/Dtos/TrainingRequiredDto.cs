using System;
using Abp.Application.Services.Dto;

namespace GRC.TrainingManagement.Dtos
{
    public class TrainingRequiredDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }
        public virtual int? SkillSetId { get; set; }
        public virtual int? SkillSetResultId { get; set; }


        public long? UserId { get; set; }
		public string FileName { get; set; }

		public string URL { get; set; }

		public string FileExtension { get; set; }
		public string ContentType { get; set; }
		public byte[] Bytes { get; set; }

	}
}