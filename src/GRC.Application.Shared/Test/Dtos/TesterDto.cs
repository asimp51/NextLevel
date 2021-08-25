
using System;
using Abp.Application.Services.Dto;

namespace GRC.Test.Dtos
{
    public class TesterDto : EntityDto
    {
		public string Description { get; set; }

		public string Color { get; set; }

		public string Code { get; set; }

		public int? ParentId { get; set; }



    }
}