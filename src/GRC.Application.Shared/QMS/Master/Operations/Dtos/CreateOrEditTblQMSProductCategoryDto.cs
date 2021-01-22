
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.Master.Operations.Dtos
{
    public class CreateOrEditTblQMSProductCategoryDto : EntityDto<int?>
    {

		[Required]
		public string ProductCategoryName { get; set; }
		
		

    }
}