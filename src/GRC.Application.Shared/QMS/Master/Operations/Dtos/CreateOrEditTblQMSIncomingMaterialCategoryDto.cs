
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.Master.Operations.Dtos
{
    public class CreateOrEditTblQMSIncomingMaterialCategoryDto : EntityDto<int?>
    {

		[Required]
		public string IncomingMaterialCategoryName { get; set; }
		
		

    }
}