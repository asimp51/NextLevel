using GRC.DocumentControl.Dtos;
using GRC.MOC.Dtos;
using GRC.MRM.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace GRC.WorkManagement.Dtos
{
    public class GetProjectFileForViewDto
    {
		public ProjectFileDto ProjectFile { get; set; }

        public ManagementOfChangeDto MOC { get; set; }

        public string ProjectName { get; set;}
        public string AutoCode { get; set; }

        public string FullName { get; set; }

        public string ApprovalStatusName { get; set; }
       
        public DateTime? LastModificationTime
        {
            get;
            set;
        }
        public byte[] Bytes { get; set; }

        public string ContentType { get; set; }

        public string FileExtension { get; set; }

        public string FileName { get; set; }

        public long? FileSize { get; set; }
        public bool ActivateFlow { get; set; }
        public virtual List<ProjectFileDto> ProjectFiles { get; set; }

        public string DocumentTypeDocumentTypeName { get; set; }

        public string DocumentCategoryDocumentCategoryName { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public IEnumerable<Employee> ProjectFileUserList { get; set; }

        public List<ProjectFileWorkflowDto> SelectedApproversId { get; set; }
        public List<ProjectFileProjectLookupTableDto> ProjectFileProjectList { get; set; }
        public List<DocumentManagementDocumentTypeLookupTableDto> DocumentManagementDocumentTypeList { get; set; }

        public List<DocumentManagementDocumentCategoryLookupTableDto> DocumentManagementDocumentCategoryList { get; set; }

        public List<DocumentManagementOrganizationUnitLookupTableDto> DocumentManagementOrganizationUnitList { get; set; }

    }
}