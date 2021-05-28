using GRC.ObjectiveManagement.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.KeyResults
{
    public class CreateOrEditKeyResultModalViewModel
    {
       public CreateOrEditKeyResultDto KeyResult { get; set; }

	   		public string ObjectiveDescription { get; set;}

		public string UserName { get; set;}


       public List<KeyResultObjectiveLookupTableDto> KeyResultObjectiveList { get; set;}

public List<KeyResultUserLookupTableDto> KeyResultUserList { get; set;}


	   public bool IsEditMode => KeyResult.Id.HasValue;
    }
}