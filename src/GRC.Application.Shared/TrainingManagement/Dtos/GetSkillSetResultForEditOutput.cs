using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.TrainingManagement.Dtos
{
    public class GetSkillSetResultForEditOutput
    {
        public CreateOrEditSkillSetResultDto SkillSetResult { get; set; }
		public List<SkillSetResultDto> MyFiles { get; set; } = new List<SkillSetResultDto>();

		public List<SkillSetResultDto> ManagerFiles { get; set; } = new List<SkillSetResultDto>();

	}
}