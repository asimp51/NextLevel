
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditTaskStatusDto : EntityDto<int?>
    {

		public string TaskName { get; set; }
		public  int SerialNo { get; set; }
		public  string Icon { get; set; }
		public string Color { get; set; }
		public  int? ProjectId { get; set; }



	}
}