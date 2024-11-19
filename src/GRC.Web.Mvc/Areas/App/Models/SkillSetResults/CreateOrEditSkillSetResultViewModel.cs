using GRC.TrainingManagement.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.Models.SkillSetResults
{
    public class CreateOrEditSkillSetResultModalViewModel
    {
        public CreateOrEditSkillSetResultDto SkillSetResult { get; set; }
		public SkillSetResultDto Files { get; set; }
		public List<SkillSetResultDto> MyFiles { get; set; }

		public List<SkillSetResultDto> ManagerFiles { get; set; }
		public long? ManagerId { get; set; }
		public IEnumerable<Employee> UserList { get; set; }

		public List<SelectListItem> SkillLevel { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Exempt from skill" },
		 new SelectListItem { Value = "2", Text = "Not yet capable, but required to be skilled" },
		 new SelectListItem { Value = "3", Text = "Some capability" },
		new SelectListItem { Value = "4", Text = "Capable" },
		new SelectListItem { Value = "5", Text = "Expert, can train others" },

	};

		public bool IsEditMode => SkillSetResult.Id.HasValue;
    }
}