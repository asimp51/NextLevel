using GRC.DocumentControl.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.DocumentManagementReviewers
{
    public class CreateOrEditDocumentManagementReviewerViewModel
    {
       public CreateOrEditDocumentManagementReviewerDto DocumentManagementReviewer { get; set; }

	   
       
	   public bool IsEditMode => DocumentManagementReviewer.Id.HasValue;
    }
}