
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentCategoryDto : EntityDto
    {
		public string CategoryName { get; set; }

		public string Fonticon { get; set; }

		public bool IsShow { get; set; }

		public bool Favorite { get; set; }

		public bool LinkedImage { get; set; }



    }
}