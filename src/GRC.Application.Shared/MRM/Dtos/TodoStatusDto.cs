
using System;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class TodoStatusDto : EntityDto
    {
		public string Name { get; set; }

		public string Color { get; set; }

		public string Icon { get; set; }



    }
}