using GRC.WorkManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ProjectFiles
{
    public class CreateOrEditProjectFileModalViewModel
    {
       public CreateProjectFileDto ProjectFile { get; set; }

	   		public string ProjectName { get; set;}

        public List<dynamic> ProjectFileUserList { get; set; }

        public List<ProjectFileWorkflowDto> SelectedApproversId { get; set; }
        public List<ProjectFileProjectLookupTableDto> ProjectFileProjectList { get; set;}


	   public bool IsEditMode => ProjectFile.Id.HasValue;
    }
}