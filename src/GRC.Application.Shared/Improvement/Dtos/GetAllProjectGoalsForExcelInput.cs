using Abp.Application.Services.Dto;
using System;

namespace GRC.Improvement.Dtos
{
    public class GetAllProjectGoalsForExcelInput
    {
		public string Filter { get; set; }


		 public string ImprovementProjectTitleFilter { get; set; }

		 		 public string GoalNameFilter { get; set; }

		 
    }
}