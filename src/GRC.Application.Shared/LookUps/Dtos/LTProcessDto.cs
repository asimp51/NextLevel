
using System;
using Abp.Application.Services.Dto;

namespace GRC.LookUps.Dtos
{
    public class LTProcessDto : EntityDto
    {
		public long DeparmentId { get; set; }

		public string ProcessName { get; set; }



    }
}