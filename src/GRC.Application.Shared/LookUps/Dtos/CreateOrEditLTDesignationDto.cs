
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditLTDesignationDto : EntityDto<int?>
    {

		[Required]
		[StringLength(LTDesignationConsts.MaxDesignationTitleLength, MinimumLength = LTDesignationConsts.MinDesignationTitleLength)]
		public string DesignationTitle { get; set; }
		
		
		public int? ParentId { get; set; }
		
		

    }
}