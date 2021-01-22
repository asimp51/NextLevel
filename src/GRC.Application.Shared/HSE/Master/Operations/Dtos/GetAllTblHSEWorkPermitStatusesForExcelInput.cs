using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEWorkPermitStatusesForExcelInput
    {
		public string Filter { get; set; }

		public string WorkPermitStatusNameFilter { get; set; }



    }
}