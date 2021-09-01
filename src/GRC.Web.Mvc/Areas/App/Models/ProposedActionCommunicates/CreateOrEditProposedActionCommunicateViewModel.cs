using GRC.CAR.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ProposedActionCommunicates
{
    public class CreateOrEditProposedActionCommunicateViewModel
    {
       public CreateOrEditProposedActionCommunicateDto ProposedActionCommunicate { get; set; }

	   		public string CorrectiveActionNCDescription { get; set;}

		public string UserName { get; set;}


       public List<ProposedActionCommunicateCorrectiveActionLookupTableDto> ProposedActionCommunicateCorrectiveActionList { get; set;}

public List<ProposedActionCommunicateUserLookupTableDto> ProposedActionCommunicateUserList { get; set;}


	   public bool IsEditMode => ProposedActionCommunicate.Id.HasValue;
    }
}