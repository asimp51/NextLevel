using GRC.CAR.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.CorrectiveActionFiles
{
    public class CreateOrEditCorrectiveActionFileViewModel
    {
       public CreateOrEditCorrectiveActionFileDto CorrectiveActionFile { get; set; }

	   		public string CorrectiveActionNCSubject { get; set;}


       public List<CorrectiveActionFileCorrectiveActionLookupTableDto> CorrectiveActionFileCorrectiveActionList { get; set;}


	   public bool IsEditMode => CorrectiveActionFile.Id.HasValue;
    }
}