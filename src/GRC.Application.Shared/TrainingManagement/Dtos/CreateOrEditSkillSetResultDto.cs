using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.TrainingManagement.Dtos
{
    public class CreateOrEditSkillSetResultDto : EntityDto<int?>
    {
		public virtual DateTime? NextAssessmentDate { get; set; }

		public int SkillSetId { get; set; }
        public int? ParentId { get; set; }
		public  long? ManagerId { get; set; }

		public string SelfNotes { get; set; }
        public string Title { get; set; }
        public string Username { get; set; }

        public long? UserId { get; set; }

		public string ManagerNotes { get; set; }

        public int? SelfAssessmentId { get; set; }

        public int? ManagerAssessmentId { get; set; }

		public string FileName { get; set; }

		public string URL { get; set; }

		public string FileExtension { get; set; }
		public string ContentType { get; set; }
		public byte[] Bytes { get; set; }
		public List<string> MyUrls { get; set; }

		public List<string> ManagerUrls { get; set; }
		 public List<TrainingRequiredDto> TrainingRequired { get; set; }


        public List<SelectListItem> SkillLevel { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Exempt from skill" },
		 new SelectListItem { Value = "2", Text = "Not yet capable, but required to be skilled" },
		 new SelectListItem { Value = "3", Text = "Some capability" },
		new SelectListItem { Value = "4", Text = "Capable" },
		new SelectListItem { Value = "5", Text = "Expert, can train others" },

	};


	}
}