
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.CAR.Dtos
{
    public class CreateOrEditFiveWhyDto : EntityDto<int?>
    {

		public string Question { get; set; }
		public int? Type { get; set; }


		public int? ParentId { get; set; }
		public int? CARId { get; set; }
        public int? IncidentId { get; set; }


        public string Code { get; set; }
		
		
		public string Color { get; set; }
		public List<CreateOrEditFiveWhyDto> Whys { get; set; }



	}
}