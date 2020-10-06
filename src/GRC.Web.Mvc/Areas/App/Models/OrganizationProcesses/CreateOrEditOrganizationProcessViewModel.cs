using GRC.InternalAudit.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.OrganizationProcesses
{
    public class CreateOrEditOrganizationProcessModalViewModel
    {
       public CreateOrEditOrganizationProcessDto OrganizationProcess { get; set; }

	   
       
	   public bool IsEditMode => OrganizationProcess.Id.HasValue;
    }
}