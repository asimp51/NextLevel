
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class CreateOrEditTblHSEEmployeeCategoryDto : EntityDto<int?>
    {

		[Required]
		public string EmployeeCategoryName { get; set; }
		
		

    }
}