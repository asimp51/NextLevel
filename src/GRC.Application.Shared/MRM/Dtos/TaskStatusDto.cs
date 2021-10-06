
using System;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class TaskStatusDto : EntityDto
    {
		public string TaskName { get; set; }

		public string Color { get; set; }



    }
}