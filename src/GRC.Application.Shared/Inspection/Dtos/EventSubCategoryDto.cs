
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class EventSubCategoryDto : EntityDto
    {
		public string SubCategory { get; set; }

		public int? EventId { get; set; }

        public virtual bool IsStatic { get; set; }


    }
}