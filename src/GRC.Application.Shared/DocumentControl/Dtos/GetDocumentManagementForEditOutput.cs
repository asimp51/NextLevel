using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class GetDocumentManagementForEditOutput
    {
		public CreateOrEditDocumentManagementDto DocumentManagement { get; set; }

		public string DisposalMethodDisposalMethodName { get; set;}

		public string DocumentTypeDocumentTypeName { get; set;}

		public string DocumentCategoryDocumentCategoryName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string UserName { get; set;}

		public string UserName2 { get; set;}


    }
}