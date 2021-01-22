
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.WasteManagement.Dtos
{
    public class CreateOrEditTblHSESolidWasteUnitDto : EntityDto<int?>
    {

		[Required]
		public string SolidWasteUnitName { get; set; }
		
		

    }
}