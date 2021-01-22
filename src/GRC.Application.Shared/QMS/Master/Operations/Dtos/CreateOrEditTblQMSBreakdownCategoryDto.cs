
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.Master.Operations.Dtos
{
    public class CreateOrEditTblQMSBreakdownCategoryDto : EntityDto<int?>
    {

		[Required]
		public string BreakdownCategoryName { get; set; }
		
		

    }
}