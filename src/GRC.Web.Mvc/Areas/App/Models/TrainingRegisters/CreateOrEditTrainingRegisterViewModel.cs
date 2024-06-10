using GRC.TrainingManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.TrainingRegisters
{
    public class CreateOrEditTrainingRegisterModalViewModel
    {
        public CreateOrEditTrainingRegisterDto TrainingRegister { get; set; }
        public List<TrainingRegisterDto> MyFiles { get; set; }

        public List<long?> Users { get; set; }

		public IEnumerable<SelectListItem> UserList{ get; set; }
		public string TrainingTitle { get; set; }

        public List<TrainingRegisterTrainingLookupTableDto> TrainingRegisterTrainingList { get; set; }

        public List<SelectListItem> SkillLevel { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Exempt from skill" },
         new SelectListItem { Value = "2", Text = "Not yet capable, but required to be skilled" },
         new SelectListItem { Value = "3", Text = "Some capability" },
        new SelectListItem { Value = "4", Text = "Capable" },
        new SelectListItem { Value = "5", Text = "Expert, can train others" },

    };
		public List<SelectListItem> FrequencyList { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Daily" },
		new SelectListItem { Value = "2", Text = "Weekly" },
		new SelectListItem { Value = "3", Text = "Monthly" },
		new SelectListItem { Value = "4", Text = "Quarterly" },
		new SelectListItem { Value = "5", Text = "Yearly" },


	};

		public bool IsEditMode => TrainingRegister.Id.HasValue;
    }
}