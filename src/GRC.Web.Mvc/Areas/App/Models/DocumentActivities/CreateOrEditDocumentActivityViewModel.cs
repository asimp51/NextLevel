using GRC.DocumentControl.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.DocumentActivities
{
    public class CreateOrEditDocumentActivityViewModel
    {
       public CreateOrEditDocumentActivityDto DocumentActivity { get; set; }

	   		public string DocumentProcessProcessName { get; set;}

		public string LTDesignationDesignationTitle { get; set;}


       public List<DocumentActivityDocumentProcessLookupTableDto> DocumentActivityDocumentProcessList { get; set;}

public List<DocumentActivityLTDesignationLookupTableDto> DocumentActivityLTDesignationList { get; set;}


	   public bool IsEditMode => DocumentActivity.Id.HasValue;
    }
}