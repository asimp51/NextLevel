
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentSubCategoryDto : EntityDto
    {
		public string Name { get; set; }

		public string Fonticon { get; set; }


		 public int? IncidentCategoryId { get; set; }

		 
    }
}