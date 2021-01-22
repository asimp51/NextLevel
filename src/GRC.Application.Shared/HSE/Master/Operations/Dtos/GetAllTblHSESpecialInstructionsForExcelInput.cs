using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSESpecialInstructionsForExcelInput
    {
		public string Filter { get; set; }

		public string SpecialInstructionNameFilter { get; set; }



    }
}