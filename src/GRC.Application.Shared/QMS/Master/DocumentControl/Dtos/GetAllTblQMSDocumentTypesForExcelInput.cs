using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.DocumentControl.Dtos
{
    public class GetAllTblQMSDocumentTypesForExcelInput
    {
		public string Filter { get; set; }

		public string DocumentTypeNameFilter { get; set; }



    }
}