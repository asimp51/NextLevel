
using System;
using Abp.Application.Services.Dto;

namespace GRC.HSE.Dtos
{
    public class HSECategoryDto : EntityDto
    {
		public string Name { get; set; }

		public int? Type { get; set; }

		public string Unit { get; set; }

		public string Fonticon { get; set; }

		public bool IsShow { get; set; }
		public bool Favorite { get; set; }

		public bool Reminder { get; set; }
		public int? Frequency { get; set; }
		public int? Impact { get; set; }
		public int? Goal { get; set; }


	}
}