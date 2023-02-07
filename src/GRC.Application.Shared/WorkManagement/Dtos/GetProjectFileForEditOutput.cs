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


    }
}