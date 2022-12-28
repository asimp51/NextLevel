using GRC.WorkManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ProjectDependencies
{
    public class CreateOrEditProjectDependencyModalViewModel
    {
       public CreateOrEditProjectDependencyDto ProjectDependency { get; set; }

	   		public string ProjectName { get; set;}


       
	   public bool IsEditMode => ProjectDependency.Id.HasValue;
    }
}