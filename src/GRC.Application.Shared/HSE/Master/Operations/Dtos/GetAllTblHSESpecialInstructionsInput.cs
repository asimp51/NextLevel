using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSESpecialInstructionsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string SpecialInstructionNameFilter { get; set; }



    }
}