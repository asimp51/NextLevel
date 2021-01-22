using GRC.OrganizationContext.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IssueTypes
{
    public class CreateOrEditIssueTypeViewModel
    {
       public CreateOrEditIssueTypeDto IssueType { get; set; }

	   
       
	   public bool IsEditMode => IssueType.Id.HasValue;
    }
}