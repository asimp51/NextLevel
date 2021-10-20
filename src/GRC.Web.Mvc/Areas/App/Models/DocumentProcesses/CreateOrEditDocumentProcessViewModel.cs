using GRC.DocumentControl.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.DocumentProcesses
{
    public class CreateOrEditDocumentProcessViewModel
    {
       public CreateOrEditDocumentProcessDto DocumentProcess { get; set; }

	   		public string DocumentManagementDocumentName { get; set;}


       public List<DocumentProcessDocumentManagementLookupTableDto> DocumentProcessDocumentManagementList { get; set;}


	   public bool IsEditMode => DocumentProcess.Id.HasValue;
    }
}