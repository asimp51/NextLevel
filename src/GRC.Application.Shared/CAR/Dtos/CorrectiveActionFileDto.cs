
using System;
using Abp.Application.Services.Dto;

namespace GRC.CAR.Dtos
{
    public class CorrectiveActionFileDto : EntityDto
    {
		public string FilePath { get; set; }

		public int? Status { get; set; }


		 public int? CorrectiveActionId { get; set; }

		 
    }
}