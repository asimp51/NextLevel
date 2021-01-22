using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetAllTblHSEOperationControlTypesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string OperationControlTypeNameFilter { get; set; }



    }
}