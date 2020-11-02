using GRC.DocumentControl.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.DocumentViewRights
{
    public class CreateOrEditDocumentViewRightModalViewModel
    {
       public CreateOrEditDocumentViewRightDto DocumentViewRight { get; set; }

	   
       
	   public bool IsEditMode => DocumentViewRight.Id.HasValue;
    }
}