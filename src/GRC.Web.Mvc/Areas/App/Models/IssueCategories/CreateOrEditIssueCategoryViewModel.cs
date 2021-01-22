using GRC.OrganizationContext.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IssueCategories
{
    public class CreateOrEditIssueCategoryViewModel
    {
       public CreateOrEditIssueCategoryDto IssueCategory { get; set; }

	   
       
	   public bool IsEditMode => IssueCategory.Id.HasValue;
    }
}