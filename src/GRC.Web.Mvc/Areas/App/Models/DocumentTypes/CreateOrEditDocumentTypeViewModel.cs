using GRC.DocumentControl.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.DocumentTypes
{
    public class CreateOrEditDocumentTypeViewModel
    {
       public CreateOrEditDocumentTypeDto DocumentType { get; set; }

	   
       
	   public bool IsEditMode => DocumentType.Id.HasValue;
    }
}