using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEMSDSTypesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string MSDSTypeNameFilter { get; set; }



    }
}