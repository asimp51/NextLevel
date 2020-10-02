using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class GetAllDisposalMethodsForExcelInput
    {
		public string Filter { get; set; }

		public string DisposalMethodNameFilter { get; set; }



    }
}