
using System;
using Abp.Application.Services.Dto;

namespace GRC.Analytics.Dtos
{
    public class AnayticsCategoryDto : EntityDto
    {
		public string DisplayName { get; set; }

		public string Description { get; set; }
        public long? ParentId { get; set; }

        public string Code { get; set; }
        public virtual int? Unit { get; set; }

        public virtual string UnitName { get; set; }

    }
}