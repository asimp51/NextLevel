using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetAllTblHSEProposedControlTypesForExcelInput
    {
		public string Filter { get; set; }

		public string ProposedControlTypeNameFilter { get; set; }



    }
}