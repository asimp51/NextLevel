using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetAllTblHSEProposedControlTypesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string ProposedControlTypeNameFilter { get; set; }



    }
}