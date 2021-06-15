using GRC.Improvement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ProjectTypes
{
    public class CreateOrEditProjectTypeViewModel
    {
       public CreateOrEditProjectTypeDto ProjectType { get; set; }

	   
       
	   public bool IsEditMode => ProjectType.Id.HasValue;
    }
}