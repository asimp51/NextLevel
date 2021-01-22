
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.FSMS.Master.PRP.Dtos
{
    public class CreateOrEditTblFSPRPCategoryDto : EntityDto<int?>
    {

		[Required]
		public string PRPCategoryName { get; set; }
		
		

    }
}