using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllAgendaMinutesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string NotesFilter { get; set; }

		public int? MaxAgendaIdFilter { get; set; }
		public int? MinAgendaIdFilter { get; set; }



    }
}