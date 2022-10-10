using GRC.WorkManagement.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ProjectAssignees
{
    public class CreateOrEditProjectAssigneeViewModel
    {
       public CreateOrEditProjectAssigneeDto ProjectAssignee { get; set; }

	   		public string ProjectName { get; set;}

		public string UserName { get; set;}


       public List<ProjectAssigneeProjectLookupTableDto> ProjectAssigneeProjectList { get; set;}

public List<ProjectAssigneeUserLookupTableDto> ProjectAssigneeUserList { get; set;}


	   public bool IsEditMode => ProjectAssignee.Id.HasValue;
    }
}