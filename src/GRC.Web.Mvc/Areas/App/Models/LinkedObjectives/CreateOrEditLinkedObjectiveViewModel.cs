using GRC.ObjectiveManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.LinkedObjectives
{
    public class CreateOrEditLinkedObjectiveViewModel
    {
       public CreateOrEditLinkedObjectiveDto LinkedObjective { get; set; }

	   		public string ObjectiveDescription { get; set;}


       public List<LinkedObjectiveObjectiveLookupTableDto> LinkedObjectiveObjectiveList { get; set;}


	   public bool IsEditMode => LinkedObjective.Id.HasValue;
    }
}