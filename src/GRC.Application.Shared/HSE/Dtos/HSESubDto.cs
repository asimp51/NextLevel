
using System;
using Abp.Application.Services.Dto;

namespace GRC.HSE.Dtos
{
    public class HSESubDto : EntityDto
    {
		public int? HSEMainId { get; set; }

		public string Unit { get; set; }


		 public int? HSECategoryId { get; set; }

		 
    }
}