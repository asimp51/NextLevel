using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class GetDocumentProcessForEditOutput
    {
		public CreateOrEditDocumentProcessDto DocumentProcess { get; set; }

		public string DocumentManagementDocumentName { get; set;}


    }
}