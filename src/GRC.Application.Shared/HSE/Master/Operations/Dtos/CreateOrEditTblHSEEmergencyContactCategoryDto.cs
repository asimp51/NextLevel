
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class CreateOrEditTblHSEEmergencyContactCategoryDto : EntityDto<int?>
    {

		[Required]
		[StringLength(TblHSEEmergencyContactCategoryConsts.MaxEmergencyContactCategoryNameLength, MinimumLength = TblHSEEmergencyContactCategoryConsts.MinEmergencyContactCategoryNameLength)]
		public string EmergencyContactCategoryName { get; set; }
		
		
		public bool IsActive { get; set; }
		
		

    }
}