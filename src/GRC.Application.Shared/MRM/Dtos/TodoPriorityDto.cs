
using System;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class TodoPriorityDto : EntityDto
    {
		public string Name { get; set; }

		public string Icon { get; set; }

		public string Color { get; set; }



    }
}