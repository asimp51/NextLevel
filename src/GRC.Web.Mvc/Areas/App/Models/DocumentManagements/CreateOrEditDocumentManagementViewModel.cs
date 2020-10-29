using GRC.DocumentControl.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.DocumentManagements
{
    public class CreateOrEditDocumentManagementViewModel
    {
       public CreateOrEditDocumentManagementDto DocumentManagement { get; set; }

	   
       
	   public bool IsEditMode => DocumentManagement.Id.HasValue;
    }
}