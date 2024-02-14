using System.Collections.Generic;

namespace GRC.TrainingManagement.Dtos
{
    public class GetSkillSetResultForViewDto
    {
        public SkillSetResultDto SkillSetResult { get; set; }
		public List<SkillSetResultDto> SkillSetResults { get; set; }

	}
}