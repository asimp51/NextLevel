using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.DocumentControl.Dtos
{
    public class GetAllTblQMSDisposalMethodsForExcelInput
    {
		public string Filter { get; set; }

		public string DisposalMethodNameFilter { get; set; }



    }
}