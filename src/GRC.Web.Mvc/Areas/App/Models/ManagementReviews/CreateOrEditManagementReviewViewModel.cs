using GRC.MRM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ManagementReviews
{
    public class CreateOrEditManagementReviewViewModel
    {
       public CreateOrEditManagementReviewDto ManagementReview { get; set; }

	   
       
	   public bool IsEditMode => ManagementReview.Id.HasValue;
    }
}