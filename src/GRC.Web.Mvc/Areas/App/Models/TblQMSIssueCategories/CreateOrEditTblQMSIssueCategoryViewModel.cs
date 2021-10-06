using GRC.QMS.Master.OrganizationContext.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblQMSIssueCategories
{
    public class CreateOrEditTblQMSIssueCategoryModalViewModel
    {
       public CreateOrEditTblQMSIssueCategoryDto TblQMSIssueCategory { get; set; }

	   
       
	   public bool IsEditMode => TblQMSIssueCategory.Id.HasValue;
    }
}