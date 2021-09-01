using GRC.CAR.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RCAProposedPersons
{
    public class CreateOrEditRCAProposedPersonViewModel
    {
       public CreateOrEditRCAProposedPersonDto RCAProposedPerson { get; set; }

	   		public string CorrectiveActionNCDescription { get; set;}

		public string UserName { get; set;}


       public List<RCAProposedPersonCorrectiveActionLookupTableDto> RCAProposedPersonCorrectiveActionList { get; set;}

public List<RCAProposedPersonUserLookupTableDto> RCAProposedPersonUserList { get; set;}


	   public bool IsEditMode => RCAProposedPerson.Id.HasValue;
    }
}