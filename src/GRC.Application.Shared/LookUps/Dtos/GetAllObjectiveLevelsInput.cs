using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllObjectiveLevelsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

        public int Type { get; set; }


    }
}