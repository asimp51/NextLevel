using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEWorkPermitTypesForExcelInput
    {
		public string Filter { get; set; }

		public string WorkPermitTypeNameFilter { get; set; }



    }
}