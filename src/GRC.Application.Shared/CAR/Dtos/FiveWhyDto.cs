
using System;
using Abp.Application.Services.Dto;

namespace GRC.CAR.Dtos
{
    public class FiveWhyDto : EntityDto
    {
		public string Question { get; set; }

		public int ParentId { get; set; }

		public string Code { get; set; }

		public string Color { get; set; }



    }
}