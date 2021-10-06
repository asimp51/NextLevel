
using System;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class TaskPriorityDto : EntityDto
    {
		public string PriorityName { get; set; }

		public string Color { get; set; }



    }
}