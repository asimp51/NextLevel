using GRC.CAR.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RCAProposeds
{
    public class CreateOrEditRCAProposedViewModel
    {
       public CreateOrEditRCAProposedDto RCAProposed { get; set; }

	   		public string CorrectiveActionNCDescription { get; set;}

		public string UserName { get; set;}


       public List<RCAProposedCorrectiveActionLookupTableDto> RCAProposedCorrectiveActionList { get; set;}

public List<RCAProposedUserLookupTableDto> RCAProposedUserList { get; set;}


	   public bool IsEditMode => RCAProposed.Id.HasValue;
    }
}