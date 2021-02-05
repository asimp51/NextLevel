using GRC.ObjectiveManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ObjectiveResponsibilities
{
    public class CreateOrEditObjectiveResponsibilityViewModel
    {
       public CreateOrEditObjectiveResponsibilityDto ObjectiveResponsibility { get; set; }

	   		public string ObjectiveDescription { get; set;}

		public string UserName { get; set;}


       public List<ObjectiveResponsibilityObjectiveLookupTableDto> ObjectiveResponsibilityObjectiveList { get; set;}


	   public bool IsEditMode => ObjectiveResponsibility.Id.HasValue;
    }
}