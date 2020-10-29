using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllAgendaTasksInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }



    }
}