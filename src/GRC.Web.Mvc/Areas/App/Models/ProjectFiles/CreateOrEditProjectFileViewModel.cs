using GRC.WorkManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using GRC.DocumentControl.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;

namespace GRC.Web.Areas.App.Models.ProjectFiles
{
    public class CreateOrEditProjectFileModalViewModel
    {
       public CreateProjectFileDto ProjectFile { get; set; }
        public string DocumentTypeDocumentTypeName { get; set; }

        public string DocumentCategoryDocumentCategoryName { get; set; }

        public string OrganizationUnitDisplayName { get; set; }
        public string ProjectName { get; set;}

        public IEnumerable<Employee> ProjectFileUserList { get; set; }

        public List<ProjectFileWorkflowDto> SelectedApproversId { get; set; }
        public List<ProjectFileProjectLookupTableDto> ProjectFileProjectList { get; set;}
        public List<DocumentManagementDocumentTypeLookupTableDto> DocumentManagementDocumentTypeList { get; set; }

        public List<DocumentManagementDocumentCategoryLookupTableDto> DocumentManagementDocumentCategoryList { get; set; }

        public IEnumerable<SelectListItem> DocumentManagementOrganizationUnitList { get; set; }
        public List<SelectListItem> MoveTo { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Move to Recycle Bin" },
        new SelectListItem { Value = "2", Text = "Delete permanently" },


    };
        public bool IsEditMode => ProjectFile.Id.HasValue;

        /// <summary>
        /// Flag to indicate this is a resubmission of a rejected document
        /// </summary>
        public bool IsResubmit { get; set; }
    }
}