
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Analytics.Dtos
{
    public class CreateOrEditAnayticsCategoryDto : EntityDto<int?>
    {

		public string DisplayName { get; set; }

		public long? ParentId { get; set; }

		public string Code { get; set; }
		public string Description { get; set; }

		public virtual int? Unit { get; set; }

		public virtual string UnitName { get; set; }

	}
}