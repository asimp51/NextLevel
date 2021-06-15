using GRC.Improvement.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ProjectResources
{
    public class CreateOrEditProjectResourceViewModel
    {
       public CreateOrEditProjectResourceDto ProjectResource { get; set; }

	   		public string ImprovementProjectTitle { get; set;}

		public string RequiredResouseTitle { get; set;}


       public List<ProjectResourceImprovementProjectLookupTableDto> ProjectResourceImprovementProjectList { get; set;}

public List<ProjectResourceRequiredResouseLookupTableDto> ProjectResourceRequiredResouseList { get; set;}


	   public bool IsEditMode => ProjectResource.Id.HasValue;
    }
}