using GRC.Improvement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ProjectBudgets
{
    public class CreateOrEditProjectBudgetViewModel
    {
       public CreateOrEditProjectBudgetDto ProjectBudget { get; set; }

	   		public string ImprovementProjectTitle { get; set;}


       public List<ProjectBudgetImprovementProjectLookupTableDto> ProjectBudgetImprovementProjectList { get; set;}


	   public bool IsEditMode => ProjectBudget.Id.HasValue;
    }
}