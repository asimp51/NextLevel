using GRC.Improvement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ProjectGoals
{
    public class CreateOrEditProjectGoalViewModel
    {
       public CreateOrEditProjectGoalDto ProjectGoal { get; set; }

	   		public string ImprovementProjectTitle { get; set;}


       public List<ProjectGoalImprovementProjectLookupTableDto> ProjectGoalImprovementProjectList { get; set;}


	   public bool IsEditMode => ProjectGoal.Id.HasValue;
    }
}