using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class GetDocumentManagementForEditOutput
    {
		public CreateOrEditDocumentManagementDto DocumentManagement { get; set; }


    }
}