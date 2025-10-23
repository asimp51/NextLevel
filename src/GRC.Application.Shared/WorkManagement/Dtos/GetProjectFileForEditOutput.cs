using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.WorkManagement.Dtos
{
    public class GetProjectFileForEditOutput
    {
		public CreateProjectFileDto ProjectFile { get; set; }
        public string DocumentTypeDocumentTypeName { get; set; }

        public string DocumentCategoryDocumentCategoryName { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string ProjectName { get; set;}

        /// <summary>
        /// Workflow definition for Custom Workflow (FlowType = 3) - reconstructed from database
        /// </summary>
        public WorkflowDefinitionDto WorkflowDefinition { get; set; }

        /// <summary>
        /// Indicates if the workflow can be edited (true if no actions taken yet)
        /// </summary>
        public bool CanEditWorkflow { get; set; }

    }
}