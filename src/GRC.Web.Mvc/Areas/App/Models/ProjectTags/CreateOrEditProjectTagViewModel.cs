using GRC.WorkManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ProjectTags
{
    public class CreateOrEditProjectTagModalViewModel
    {
       public CreateOrEditProjectTagDto ProjectTag { get; set; }

	   		public string ProjectName { get; set;}


       public List<ProjectTagProjectLookupTableDto> ProjectTagProjectList { get; set;}


	   public bool IsEditMode => ProjectTag.Id.HasValue;
    }
}