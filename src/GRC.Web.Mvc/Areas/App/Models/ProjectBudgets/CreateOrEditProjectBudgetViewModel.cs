using GRC.Improvement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using GRC.Web.Areas.App.Models.Todolists;

namespace GRC.Web.Areas.App.Models.ProjectBudgets
{
    public class CreateOrEditProjectBudgetModalViewModel
    {
       public CreateOrEditProjectBudgetDto ProjectBudget { get; set; }
        public List<CreateOrEditProjectBudgetDto> ProjectBudgets { get; set; }

        public string ImprovementProjectTitle { get; set;}

        public CreateOrEditTodolistViewModel Todo { get; set; }

        public List<ProjectBudgetImprovementProjectLookupTableDto> ProjectBudgetImprovementProjectList { get; set;}


	   public bool IsEditMode => ProjectBudget.Id.HasValue;
    }
}