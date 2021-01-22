using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEWorkPermitTypesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string WorkPermitTypeNameFilter { get; set; }



    }
}