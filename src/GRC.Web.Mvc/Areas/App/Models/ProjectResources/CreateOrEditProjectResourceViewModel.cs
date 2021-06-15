using GRC.Improvement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ProjectResources
{
    public class CreateOrEditProjectResourceViewModel
    {
       public CreateOrEditProjectResourceDto ProjectResource { get; set; }

	   
       
	   public bool IsEditMode => ProjectResource.Id.HasValue;
    }
}