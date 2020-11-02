using GRC.DocumentControl.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.DocumentChangeRights
{
    public class CreateOrEditDocumentChangeRightViewModel
    {
       public CreateOrEditDocumentChangeRightDto DocumentChangeRight { get; set; }

	   
       
	   public bool IsEditMode => DocumentChangeRight.Id.HasValue;
    }
}