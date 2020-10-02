using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class GetAllDocumentTypesForExcelInput
    {
		public string Filter { get; set; }

		public string DocumentTypeNameFilter { get; set; }



    }
}