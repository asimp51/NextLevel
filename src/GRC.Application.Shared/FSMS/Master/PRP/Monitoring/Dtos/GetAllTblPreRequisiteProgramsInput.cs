using Abp.Application.Services.Dto;
using System;

namespace GRC.FSMS.Master.PRP.Monitoring.Dtos
{
    public class GetAllTblPreRequisiteProgramsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string NameofthePreRequisiteprogramFilter { get; set; }



    }
}