
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;

namespace GRC.CAR.Dtos
{
    public class FiveWhyDto : EntityDto
    {
		public string Question { get; set; }

		public int? ParentId { get; set; }

		public string Code { get; set; }
		public int RowNo { get; set; }
		public int Why { get; set; }

		public string Hierarchy { get; set; }
		public string Color { get; set; }

		//public List<FiveWhyDto> Whys { get; set; }


	}
}