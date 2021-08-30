using GRC.CAR.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.CorrectiveActionCommunicates
{
    public class CreateOrEditCorrectiveActionCommunicateViewModel
    {
       public CreateOrEditCorrectiveActionCommunicateDto CorrectiveActionCommunicate { get; set; }

	   		public string UserName { get; set;}

		public string CorrectiveActionNCDescription { get; set;}


       public List<CorrectiveActionCommunicateUserLookupTableDto> CorrectiveActionCommunicateUserList { get; set;}

public List<CorrectiveActionCommunicateCorrectiveActionLookupTableDto> CorrectiveActionCommunicateCorrectiveActionList { get; set;}


	   public bool IsEditMode => CorrectiveActionCommunicate.Id.HasValue;
    }
}