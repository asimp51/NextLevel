using GRC.QMS.Master.OrganizationContext.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblQMSIssueTypes
{
    public class CreateOrEditTblQMSIssueTypeViewModel
    {
       public CreateOrEditTblQMSIssueTypeDto TblQMSIssueType { get; set; }

	   
       
	   public bool IsEditMode => TblQMSIssueType.Id.HasValue;
    }
}