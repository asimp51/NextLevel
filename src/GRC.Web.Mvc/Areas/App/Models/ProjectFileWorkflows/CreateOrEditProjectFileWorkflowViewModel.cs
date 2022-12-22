using GRC.WorkManagement.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ProjectFileWorkflows
{
    public class CreateOrEditProjectFileWorkflowModalViewModel
    {
       public CreateOrEditProjectFileWorkflowDto ProjectFileWorkflow { get; set; }

	   		public string UserName { get; set;}

		public string ProjectFileFileName { get; set;}


       public List<ProjectFileWorkflowUserLookupTableDto> ProjectFileWorkflowUserList { get; set;}

public List<ProjectFileWorkflowProjectFileLookupTableDto> ProjectFileWorkflowProjectFileList { get; set;}


	   public bool IsEditMode => ProjectFileWorkflow.Id.HasValue;
    }
}