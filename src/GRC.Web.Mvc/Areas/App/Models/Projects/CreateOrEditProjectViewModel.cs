using GRC.WorkManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Projects
{
    public class CreateOrEditProjectModalViewModel
    {
       public CreateOrEditProjectDto Project { get; set; }

	   
       
	   public bool IsEditMode => Project.Id.HasValue;
    }
}